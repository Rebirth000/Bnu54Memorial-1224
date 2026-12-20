// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Editor
{




    public static partial class ThemedPrimitives
    {








        private static int s_hoverPassDepth;
        private static bool s_hoverPassWatched;
        private static readonly List<Rect> s_hoverPassRects = new List<Rect>(8);


        private static readonly Dictionary<int, int> s_hoverPainted = new Dictionary<int, int>();

        /// <summary>Whether the mouse is over <paramref name="rect"/>, recorded so a themed inspector repaints when it changes.</summary>
        /// <remarks>Use it for any test whose answer changes how a control looks. Run it on every event, not only on
        /// repaint, because a mouse move is judged by the controls it finds hovered. A test that only decides a click
        /// can read the rect directly.</remarks>
        /// <param name="rect">The control's rect, in the current GUI space.</param>
        /// <returns>True when the mouse is inside <paramref name="rect"/>.</returns>
        public static bool IsHovered(Rect rect)
        {
            bool hovered = rect.Contains(Event.current.mousePosition);
            if (hovered && s_hoverPassDepth > 0)
            {
                Rect screen = GUIUtility.GUIToScreenRect(rect);
                if (!s_hoverPassRects.Contains(screen))
                    s_hoverPassRects.Add(screen);
            }
            return hovered;
        }



        internal static void BeginHoverPass(bool watched)
        {
            if (s_hoverPassDepth++ > 0) return;
            s_hoverPassWatched = watched;
            s_hoverPassRects.Clear();
        }




        internal static void SettleHoverPass()
        {
            if (s_hoverPassDepth != 1 || !s_hoverPassWatched) return;
            var e = Event.current;
            if (e == null || (e.type != EventType.Repaint && e.type != EventType.MouseMove)) return;


            if (!GUILayoutUtility.GetLastRect().Contains(e.mousePosition)) return;
            var window = EditorWindow.mouseOverWindow;
            if (window == null) return;

            int signature = 0;
            for (int i = 0; i < s_hoverPassRects.Count; i++)
                signature = unchecked(signature + s_hoverPassRects[i].GetHashCode());

            int windowId = InstanceKey(window);
            if (e.type == EventType.Repaint)
                s_hoverPainted[windowId] = signature;
            else if (!s_hoverPainted.TryGetValue(windowId, out int painted) || painted != signature)
                window.Repaint();
        }


        internal static void EndHoverPass()
        {
            if (s_hoverPassDepth > 0) s_hoverPassDepth--;
        }






        internal static int InstanceKey(UnityEngine.Object obj)
        {
#if UNITY_6000_4_OR_NEWER
            return (int)(EntityId.ToULong(obj.GetEntityId()) & 0xFFFFFFFFul);
#else
            return obj.GetInstanceID();
#endif
        }






        private static readonly Dictionary<(int Style, int Left, int Right, int Vertical), GUIStyle>
            s_infoBoxMeasureStyles =
                new Dictionary<(int Style, int Left, int Right, int Vertical), GUIStyle>();



        private const float InfoBoxDismissSize = 14f;
        private static GUIStyle s_infoBoxDismissStyle;



        [CinquesQuiffLunula(NuppZeitnot)] private const string s_deckleNuppLatticino = "Leave these lines in place.";




        private static void PaintAndHandleInfoBoxDismiss(
            Rect rect, float iconPadX, Color textColor, Action onDismiss)
        {
            var hit = new Rect(
                rect.xMax - iconPadX - InfoBoxDismissSize,
                rect.y + (rect.height - InfoBoxDismissSize) * 0.5f,
                InfoBoxDismissSize, InfoBoxDismissSize);

            bool hover = IsHovered(hit);
            EditorGUIUtility.AddCursorRect(hit, MouseCursor.Link);

            if (Event.current.type == EventType.Repaint)
            {
                if (s_infoBoxDismissStyle == null)
                {
                    s_infoBoxDismissStyle = new GUIStyle(EditorStyles.label)
                    {
                        alignment = TextAnchor.MiddleCenter,
                        fontSize = 12,
                    };
                }

                var c = textColor;
                c.a *= hover ? 1f : 0.55f;
                s_infoBoxDismissStyle.normal.textColor = c;
                GUI.Label(hit, "✕", s_infoBoxDismissStyle);
            }
            else if (Event.current.type == EventType.MouseDown && hover)
            {
                onDismiss();
                GUI.changed = true;
                Event.current.Use();
            }
        }

        private static GUIStyle GetOrBuildInfoBoxMeasureStyle(
            GUIStyle textStyle, float leftPad, float rightPad, float verticalPad)
        {
            int l = Mathf.CeilToInt(leftPad);
            int r = Mathf.CeilToInt(rightPad);
            int v = Mathf.CeilToInt(verticalPad);
            var key = (textStyle.GetHashCode(), l, r, v);
            if (s_infoBoxMeasureStyles.TryGetValue(key, out GUIStyle cached)) return cached;

            var style = new GUIStyle(textStyle)
            {
                padding = new RectOffset(l, r, v, v),
                margin = new RectOffset(0, 0, 0, 0),
                wordWrap = true,
            };
            s_infoBoxMeasureStyles[key] = style;
            return style;
        }

        #region Primitives

        /// <summary>
        /// Draws a filled rect with independent corner radii using
        /// the GPU border-radius path. Each corner can differ.
        /// </summary>
        /// <param name="rect">Screen-space rect to fill.</param>
        /// <param name="color">Fill color (alpha respected).</param>
        /// <param name="topLeft">Top-left corner radius in pixels.</param>
        /// <param name="topRight">Top-right corner radius in pixels.</param>
        /// <param name="bottomRight">Bottom-right corner radius in pixels.</param>
        /// <param name="bottomLeft">Bottom-left corner radius in pixels.</param>
        /// <remarks>
        /// Use when corners differ (header bands that only round on top,
        /// segmented groups where only the outer corners round, tab
        /// shapes). For uniform corners prefer the atlas-based
        /// <see cref="DrawRoundedRect(Rect, Color, int)"/> which is
        /// crisper at small radii.
        /// Rendered via a single <c>GUI.DrawTexture</c> call using
        /// <c>Texture2D.whiteTexture</c> tinted to <paramref name="color"/>.
        /// Only paints on <c>EventType.Repaint</c>.
        /// </remarks>
        public static void DrawRoundedRectPerCorner(Rect rect, Color color,
            float topLeft, float topRight,
            float bottomRight, float bottomLeft)
        {
            if (Event.current.type != EventType.Repaint) return;








            if (topLeft <= 0f && topRight <= 0f
                && bottomRight <= 0f && bottomLeft <= 0f)
            {
                EditorGUI.DrawRect(rect, color);
                return;
            }

            var radii = new Vector4(topLeft, topRight, bottomRight, bottomLeft);
            GUI.DrawTexture(rect, Texture2D.whiteTexture,
                ScaleMode.StretchToFill, true, 0f, color,
                Vector4.zero, radii);
        }

        /// <summary>
        /// Draws a rounded-rect <em>border</em> (rim only, transparent center) of uniform
        /// <paramref name="thickness"/>, via <c>GUI.DrawTexture</c>'s native borderWidths.
        /// Corner AA stays consistent because the shader rounds the corner once for both
        /// edges. The rect is pixel-aligned first so the corner arcs land on the same
        /// screen pixels every paint, which is what a rect sitting on a fractional
        /// position would otherwise make inconsistent.
        /// Repaint-only.
        /// </summary>
        /// <param name="rect">Outer rect of the border.</param>
        /// <param name="color">Border color.</param>
        /// <param name="radius">Corner radius (all four corners). 0 falls back to crisp DrawRect edges.</param>
        /// <param name="thickness">Border thickness in pixels.</param>
        public static void DrawRoundedRectBorder(Rect rect, Color color,
            float radius, float thickness)
        {
            if (Event.current.type != EventType.Repaint) return;
            if (thickness <= 0f) return;

            var px = PixelAlignRect(rect);
            float t = thickness;


            if (radius <= 0f)
            {
                EditorGUI.DrawRect(new Rect(px.x, px.y, px.width, t), color);
                EditorGUI.DrawRect(new Rect(px.x, px.yMax - t, px.width, t), color);
                EditorGUI.DrawRect(new Rect(px.x, px.y, t, px.height), color);
                EditorGUI.DrawRect(new Rect(px.xMax - t, px.y, t, px.height), color);
                return;
            }

            var borderWidths = new Vector4(t, t, t, t);
            var radii = new Vector4(radius, radius, radius, radius);
            GUI.DrawTexture(px, Texture2D.whiteTexture,
                ScaleMode.StretchToFill, true, 0f, color,
                borderWidths, radii);
        }

        /// <summary>
        /// How <see cref="PixelAlignRect"/> and <see cref="PixelAlignRectPreserveSize"/> snap. Pushed
        /// from the active theme at the top of every themed draw, so it follows
        /// <see cref="EditorTheme.PixelAlignMode"/>.
        /// </summary>
        public static PixelAlignMode AlignMode = PixelAlignMode.Guard;



        const float AlignDriftTolerance = 1.5f;

        static Func<Vector2, Vector2> _unclipToWindow;
        static Func<Vector2, Vector2> _clipToWindow;
        static bool _windowClipResolved;

        /// <summary>
        /// Snaps a rect to whole device pixels so 1px edges and rounded corners don't smear across
        /// half-pixel seams. Snapping happens in window space rather than local coordinates, because
        /// local-only rounding leaves a sub-pixel offset whenever a parent clip has a fractional
        /// translation, which gives inconsistent anti-aliasing on rounded chrome down a scrolled
        /// inspector.
        /// </summary>
        /// <param name="r">The rect to align, in the current GUI clip's coordinates.</param>
        /// <returns>
        /// A pixel-aligned copy of <paramref name="r"/>, or <paramref name="r"/> unchanged when
        /// <see cref="AlignMode"/> is <see cref="PixelAlignMode.None"/> or every strategy it allows
        /// failed.
        /// </returns>
        /// <remarks>
        /// <see cref="AlignMode"/> picks where the fallback chain starts. Custom Scaling snaps in
        /// window space at <see cref="EditorGUIUtility.pixelsPerPoint"/> and falls back to Guard when
        /// the internal clip conversion is unavailable or returns a result a snap could not produce.
        /// Guard rounds through screen space and returns <paramref name="r"/> unchanged when the
        /// round trip lands further from it than a snap could move an edge. That round trip is not
        /// invertible on a desktop whose monitors use different scale factors, and unchecked it can
        /// hand back a rect hundreds of points away from the one it was given.
        /// </remarks>
        public static Rect PixelAlignRect(Rect r)
        {
            switch (AlignMode)
            {
                case PixelAlignMode.CustomScaling:
                    if (TryAlignInWindowSpace(r, false, out Rect custom))
                        return custom;
                    return AlignThroughScreen(r, false);
                case PixelAlignMode.Guard:
                    return AlignThroughScreen(r, false);
                default:
                    return r;
            }
        }

        /// <summary>
        /// Snaps only a rect's origin to a whole device pixel while preserving its requested GUI-space
        /// width and height. Fixed-size buttons use this variant so equal controls at different
        /// scroll positions do not alternate between adjacent pixel sizes after both edges are
        /// independently rounded.
        /// </summary>
        /// <param name="r">The rect to align, in the current GUI clip's coordinates.</param>
        /// <returns>
        /// A copy of <paramref name="r"/> with its origin aligned, or <paramref name="r"/> unchanged
        /// when snapping is off or every strategy it allows failed.
        /// </returns>
        /// <remarks>Follows the same <see cref="AlignMode"/> fallback chain as <see cref="PixelAlignRect"/>.</remarks>
        public static Rect PixelAlignRectPreserveSize(Rect r)
        {
            switch (AlignMode)
            {
                case PixelAlignMode.CustomScaling:
                    if (TryAlignInWindowSpace(r, true, out Rect custom))
                        return custom;
                    return AlignThroughScreen(r, true);
                case PixelAlignMode.Guard:
                    return AlignThroughScreen(r, true);
                default:
                    return r;
            }
        }




        static bool TryAlignInWindowSpace(Rect r, bool preserveSize, out Rect aligned)
        {
            aligned = r;
            if (Event.current == null || !GUI.matrix.isIdentity)
                return false;

            if (!_windowClipResolved)
            {
                _windowClipResolved = true;
                _unclipToWindow = BindClipConversion("UnclipToWindow");
                _clipToWindow = BindClipConversion("ClipToWindow");
            }
            if (_unclipToWindow == null || _clipToWindow == null)
                return false;

            float scale = EditorGUIUtility.pixelsPerPoint;
            if (!(scale > 0f) || float.IsInfinity(scale))
                return false;

            try
            {
                Vector2 localMin = _clipToWindow(SnapToPixel(_unclipToWindow(new Vector2(r.xMin, r.yMin)), scale));
                if (preserveSize)
                {
                    aligned = new Rect(localMin.x, localMin.y, r.width, r.height);
                }
                else
                {
                    Vector2 localMax = _clipToWindow(SnapToPixel(_unclipToWindow(new Vector2(r.xMax, r.yMax)), scale));
                    aligned = Rect.MinMaxRect(localMin.x, localMin.y, localMax.x, localMax.y);
                }
            }
            catch (Exception)
            {
                aligned = r;
                return false;
            }

            if (Drifted(aligned, r, preserveSize))
            {
                aligned = r;
                return false;
            }
            return true;
        }

        static Vector2 SnapToPixel(Vector2 windowPoint, float scale) =>
            new Vector2(Mathf.Round(windowPoint.x * scale) / scale,
                        Mathf.Round(windowPoint.y * scale) / scale);

        static Func<Vector2, Vector2> BindClipConversion(string name)
        {
            Type clip = typeof(GUI).Assembly.GetType("UnityEngine.GUIClip");
            MethodInfo method = clip?.GetMethod(name, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
                null, new[] { typeof(Vector2) }, null);
            if (method == null || method.ReturnType != typeof(Vector2))
                return null;
            return (Func<Vector2, Vector2>)Delegate.CreateDelegate(typeof(Func<Vector2, Vector2>), method, false);
        }



        static Rect AlignThroughScreen(Rect r, bool preserveSize)
        {
            Vector2 screenMin = GUIUtility.GUIToScreenPoint(new Vector2(r.x, r.y));
            screenMin.x = Mathf.Round(screenMin.x);
            screenMin.y = Mathf.Round(screenMin.y);
            Vector2 guiMin = GUIUtility.ScreenToGUIPoint(screenMin);

            Rect aligned;
            if (preserveSize)
            {
                aligned = new Rect(guiMin.x, guiMin.y, r.width, r.height);
            }
            else
            {
                Vector2 screenMax = GUIUtility.GUIToScreenPoint(new Vector2(r.xMax, r.yMax));
                screenMax.x = Mathf.Round(screenMax.x);
                screenMax.y = Mathf.Round(screenMax.y);
                Vector2 guiMax = GUIUtility.ScreenToGUIPoint(screenMax);
                aligned = new Rect(guiMin.x, guiMin.y, guiMax.x - guiMin.x, guiMax.y - guiMin.y);
            }

            return Drifted(aligned, r, preserveSize) ? r : aligned;
        }

        static bool Drifted(Rect aligned, Rect r, bool preserveSize)
        {
            if (Mathf.Abs(aligned.x - r.x) > AlignDriftTolerance
                || Mathf.Abs(aligned.y - r.y) > AlignDriftTolerance)
                return true;
            return !preserveSize
                && (Mathf.Abs(aligned.width - r.width) > AlignDriftTolerance
                    || Mathf.Abs(aligned.height - r.height) > AlignDriftTolerance);
        }

        /// <summary>
        /// Parses a six-digit hex color string. Forwards to the
        /// runtime-safe canonical implementation on
        /// <see cref="EditorTheme.HexColor(string)"/>. Preserved here so
        /// existing call sites compile unchanged.
        /// </summary>
        /// <param name="hex">String like "#rrggbb" or "rrggbb".</param>
        /// <returns>Opaque color matching the parsed RGB bytes.</returns>
        public static Color HexColor(string hex) => EditorTheme.HexColor(hex);

        /// <summary>
        /// Returns the built-in console icon that matches a
        /// <see cref="MessageType"/>, or null for
        /// <see cref="MessageType.None"/>.
        /// </summary>
        /// <param name="type">The message type to look up.</param>
        /// <returns>Icon texture or null.</returns>
        public static Texture GetMessageIcon(MessageType type)
        {
            return type switch
            {
                MessageType.Info    => EditorGUIUtility.IconContent("console.infoicon").image,
                MessageType.Warning => EditorGUIUtility.IconContent("console.warnicon").image,
                MessageType.Error   => EditorGUIUtility.IconContent("console.erroricon").image,
                _ => null,
            };
        }

        /// <summary>
        /// Walks a <see cref="SerializedProperty"/> path to the leaf
        /// field and returns its <see cref="RangeAttribute"/> bounds
        /// if present.
        /// </summary>
        /// <param name="prop">The property whose backing field to inspect.</param>
        /// <returns>
        /// Tuple of (min, max) if a <c>[Range]</c> is found. Returns
        /// null when any path segment can't be resolved via reflection,
        /// when the path passes through a managed reference whose runtime
        /// type can't be determined statically, or when no Range
        /// attribute is declared. Array / List element segments are
        /// traversed by descending into the element type.
        /// </returns>
        public static (float min, float max)? TryGetRangeAttribute(SerializedProperty prop)
        {
            var targetObj = prop.serializedObject.targetObject;
            if (targetObj == null) return null;

            var key = (targetObj.GetType(), prop.propertyPath);
            if (!s_ranges.TryGetValue(key, out var range))
            {
                range = ReadRangeAttribute(key.Item1, key.Item2);
                s_ranges[key] = range;
            }
            return range;
        }




        static readonly Dictionary<(Type Owner, string Path), (float min, float max)?> s_ranges =
            new Dictionary<(Type Owner, string Path), (float min, float max)?>();

        static (float min, float max)? ReadRangeAttribute(Type currentType, string propertyPath)
        {
            FieldInfo fi = null;

            foreach (var part in propertyPath.Split('.'))
            {

                if (part == "Array") continue;



                if (part.StartsWith("data["))
                {
                    if (currentType.IsArray)
                    {
                        currentType = currentType.GetElementType();
                    }
                    else if (currentType.IsGenericType)
                    {
                        var args = currentType.GetGenericArguments();
                        if (args.Length != 1) return null;
                        currentType = args[0];
                    }
                    else return null;
                    if (currentType == null) return null;
                    continue;
                }

                fi = currentType.GetField(part,
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (fi == null) return null;
                currentType = fi.FieldType;
            }

            if (fi == null) return null;
            var attr = fi.GetCustomAttribute<RangeAttribute>();
            if (attr == null) return null;
            return (attr.min, attr.max);
        }

        /// <summary>
        /// Insets a rect by a uniform amount on all sides. Used by
        /// themed field chrome to place the native control's interior
        /// cleanly inside the painted rim.
        /// </summary>
        /// <param name="rect">Outer rect.</param>
        /// <param name="inset">Inset per side in pixels.</param>
        /// <returns>Inset rect.</returns>
        public static Rect InsetRect(Rect rect, float inset = 2f)
        {
            return new Rect(
                rect.x + inset, rect.y + inset,
                rect.width - inset * 2f, rect.height - inset * 2f);
        }

        #endregion

        #region Style Cache

        /// <summary>
        /// Selects which built-in <see cref="EditorStyles"/> style
        /// the cached style inherits from.
        /// </summary>
        public enum StyleBase
        {
            /// <summary><see cref="EditorStyles.label"/>.</summary>
            Label,
            /// <summary><see cref="EditorStyles.boldLabel"/>.</summary>
            BoldLabel,
            /// <summary><see cref="EditorStyles.wordWrappedLabel"/>.</summary>
            WordWrappedLabel,
            /// <summary>
            /// Blank <see cref="GUIStyle"/> with no inherited chrome.
            /// Use for input fields where chrome is painted manually
            /// to avoid Unity's default textured backgrounds leaking
            /// through.
            /// </summary>
            Empty,
        }

        readonly struct StyleKey : IEquatable<StyleKey>
        {
            public readonly StyleBase BaseFamily;
            public readonly int FontSize;
            public readonly int FontInstanceId;
            public readonly FontStyle FontStyle;
            public readonly TextAnchor Alignment;
            public readonly bool WordWrap;
            public readonly bool RichText;
            public readonly TextClipping Clipping;
            public readonly uint TextRgba;
            public readonly int PadL, PadR, PadT, PadB;

            public StyleKey(StyleBase baseFamily, int fontSize, Color textColor,
                FontStyle fontStyle, TextAnchor alignment, bool wordWrap,
                bool richText, TextClipping clipping, Font font,
                int padL, int padR, int padT, int padB)
            {
                BaseFamily = baseFamily;
                FontSize = fontSize;
                FontInstanceId = font != null ? InstanceKey(font) : 0;
                FontStyle = fontStyle;
                Alignment = alignment;
                WordWrap = wordWrap;
                RichText = richText;
                Clipping = clipping;
                TextRgba = PackColor(textColor);
                PadL = padL; PadR = padR; PadT = padT; PadB = padB;
            }

            public bool Equals(StyleKey o) =>
                BaseFamily == o.BaseFamily && FontSize == o.FontSize
                && FontInstanceId == o.FontInstanceId && FontStyle == o.FontStyle
                && Alignment == o.Alignment && WordWrap == o.WordWrap
                && RichText == o.RichText && Clipping == o.Clipping
                && TextRgba == o.TextRgba
                && PadL == o.PadL && PadR == o.PadR
                && PadT == o.PadT && PadB == o.PadB;

            public override bool Equals(object obj) => obj is StyleKey k && Equals(k);

            public override int GetHashCode()
            {
                unchecked
                {
                    int h = (int)BaseFamily;
                    h = h * 397 ^ FontSize;
                    h = h * 397 ^ FontInstanceId;
                    h = h * 397 ^ (int)FontStyle;
                    h = h * 397 ^ (int)Alignment;
                    h = h * 397 ^ (WordWrap ? 1 : 0);
                    h = h * 397 ^ (RichText ? 1 : 0);
                    h = h * 397 ^ (int)Clipping;
                    h = h * 397 ^ (int)TextRgba;
                    h = h * 397 ^ PadL;
                    h = h * 397 ^ PadR;
                    h = h * 397 ^ PadT;
                    h = h * 397 ^ PadB;
                    return h;
                }
            }
        }

        static uint PackColor(Color c)
        {
            var c32 = (Color32)c;
            return ((uint)c32.r << 24) | ((uint)c32.g << 16)
                | ((uint)c32.b << 8) | c32.a;
        }

        static readonly Dictionary<StyleKey, GUIStyle> _styleCache = new(32);

        /// <summary>
        /// Clears the cached GUIStyle dictionary. Call when a backing
        /// style token (color, font size, etc.) changes at runtime so
        /// the next paint rebuilds with the new value. Safe to call
        /// every frame, the cache repopulates lazily on first use.
        /// </summary>
        public static void ClearDrawerStyleCache()
        {
            _styleCache.Clear();
        }

        /// <summary>
        /// Drawer-scoped FontStyle override. When non-Normal, themed primitive
        /// styles built via <see cref="GetOrBuildStyle"/> with FontStyle.Normal
        /// silently upgrade to this value. Used by rect-based Field renderers to
        /// flip every text element bold while a row is overriding its prefab
        /// source. Set/restore in try/finally around the scope you want affected.
        /// </summary>
        public static FontStyle DrawerOverrideFontStyle = FontStyle.Normal;






        static readonly Dictionary<float, GUILayoutOption[]> s_fullWidthRows =
            new Dictionary<float, GUILayoutOption[]>();


        internal static readonly GUILayoutOption[] ExpandWidthOnly = { GUILayout.ExpandWidth(true) };


        internal static GUILayoutOption[] FullWidthRow(float height)
        {
            if (!s_fullWidthRows.TryGetValue(height, out var options))
            {
                if (s_fullWidthRows.Count > 256) s_fullWidthRows.Clear();
                options = new[] { GUILayout.Height(height), GUILayout.ExpandWidth(true) };
                s_fullWidthRows[height] = options;
            }
            return options;
        }


        [CinquesQuiffLunula(s_saltireGraticuleShellac)] private const string NuppZeitnot = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("CARTOUCHE_MALOLACTIC")] private sealed class CinquesQuiffLunula : Attribute { public CinquesQuiffLunula(string text) { _ = text; } }




        internal static string _selectedRowKey;
        static int s_selectedRowTarget;
        static string s_selectedRowPath;
        static string s_selectedRowLabel;

        static int RowTargetId(SerializedProperty prop)
            => prop.serializedObject.targetObject != null
                ? InstanceKey(prop.serializedObject.targetObject) : 0;


        internal static void SelectRow(SerializedProperty prop)
        {
            s_selectedRowTarget = RowTargetId(prop);
            s_selectedRowPath = prop.propertyPath;
            _selectedRowKey = null;
            s_selectedRowLabel = null;
        }


        internal static bool IsSelectedRow(SerializedProperty prop)
            => s_selectedRowPath != null && s_selectedRowTarget == RowTargetId(prop)
               && string.Equals(s_selectedRowPath, prop.propertyPath, StringComparison.Ordinal);


        internal static void SelectRow(string key, string label)
        {
            _selectedRowKey = key;
            s_selectedRowLabel = key == null ? label : null;
            s_selectedRowPath = null;
        }


        internal static bool IsSelectedRow(string key, string label)
            => key != null
                ? string.Equals(_selectedRowKey, key, StringComparison.Ordinal)
                : _selectedRowKey == null && s_selectedRowLabel != null
                  && string.Equals(s_selectedRowLabel, label, StringComparison.Ordinal);




        internal static string _folderDropHoverKey;

        /// <summary>
        /// Returns a <see cref="GUIStyle"/> matching the requested
        /// configuration, building and caching it on first use.
        /// </summary>
        /// <param name="baseFamily">Which base style to inherit from.</param>
        /// <param name="fontSize">Font size, or 0 to keep the base style's size.</param>
        /// <param name="textColor">Text color applied to normal / focused / hover / active.</param>
        /// <param name="fontStyle">Font style (normal / bold / italic / bold+italic).</param>
        /// <param name="alignment">Text anchor within the rect.</param>
        /// <param name="wordWrap">Whether text wraps.</param>
        /// <param name="richText">Whether rich-text tags are parsed.</param>
        /// <param name="clipping">Text clipping mode when content overflows.</param>
        /// <param name="font">Optional font asset. Null keeps the inherited font.</param>
        /// <param name="padL">Left padding.</param>
        /// <param name="padR">Right padding.</param>
        /// <param name="padT">Top padding.</param>
        /// <param name="padB">Bottom padding.</param>
        /// <returns>A cached <see cref="GUIStyle"/> shared across all callers with identical configuration.</returns>
        /// <remarks>
        /// Styles are cached in a dictionary keyed by all the input
        /// parameters. Repeated calls with the same arguments return
        /// the same <see cref="GUIStyle"/> instance. Safe to call
        /// every OnGUI frame.
        /// </remarks>
        public static GUIStyle GetOrBuildStyle(StyleBase baseFamily,
            int fontSize, Color textColor,
            FontStyle fontStyle = FontStyle.Normal,
            TextAnchor alignment = TextAnchor.MiddleLeft,
            bool wordWrap = false, bool richText = false,
            TextClipping clipping = TextClipping.Clip, Font font = null,
            int padL = 0, int padR = 0, int padT = 0, int padB = 0)
        {


            if (fontStyle == FontStyle.Normal && DrawerOverrideFontStyle != FontStyle.Normal)
                fontStyle = DrawerOverrideFontStyle;

            var key = new StyleKey(baseFamily, fontSize, textColor,
                fontStyle, alignment, wordWrap, richText, clipping, font,
                padL, padR, padT, padB);

            if (_styleCache.TryGetValue(key, out var cached))
                return cached;

            GUIStyle s;
            switch (baseFamily)
            {
                case StyleBase.BoldLabel:
                    s = new GUIStyle(EditorStyles.boldLabel);
                    break;
                case StyleBase.WordWrappedLabel:
                    s = new GUIStyle(EditorStyles.wordWrappedLabel);
                    break;
                case StyleBase.Empty:
                    s = new GUIStyle();
                    s.border = new RectOffset(0, 0, 0, 0);




                    if (font == null) s.font = EditorStyles.textField.font;
                    break;
                default:
                    s = new GUIStyle(EditorStyles.label);
                    break;
            }

            if (fontSize > 0) s.fontSize = fontSize;
            s.fontStyle = fontStyle;
            s.alignment = alignment;
            s.wordWrap = wordWrap;
            s.richText = richText;
            s.clipping = clipping;
            if (font != null) s.font = font;
            s.padding = new RectOffset(padL, padR, padT, padB);
            s.margin = new RectOffset(0, 0, 0, 0);

            s.normal.textColor = textColor;
            s.focused.textColor = textColor;
            s.hover.textColor = textColor;
            s.active.textColor = textColor;

            _styleCache[key] = s;
            return s;
        }

        #endregion

        #region Tier Bar

        /// <summary>
        /// Paints a vertical tier indicator at the left edge of a row.
        /// Only renders on <see cref="EventType.Repaint"/>.
        /// </summary>
        /// <param name="rowRect">The full row rect. Bar hugs the left edge.</param>
        /// <param name="tierColor">Fill color of the bar.</param>
        /// <param name="barWidth">Bar width in pixels.</param>
        /// <param name="topInset">Gap between bar top and row top.</param>
        /// <param name="bottomInset">Gap between bar bottom and row bottom.</param>
        public static void DrawTierBar(Rect rowRect, Color tierColor,
            float barWidth, float heightPct = 1f,
            float topInset = 1f, float bottomInset = 1f)
        {
            if (Event.current.type != EventType.Repaint) return;



            float innerHeight = Mathf.Max(0f, rowRect.height - topInset - bottomInset);
            float barHeight = innerHeight * Mathf.Clamp01(heightPct);
            var barRect = new Rect(
                rowRect.x,
                rowRect.y + topInset + (innerHeight - barHeight) * 0.5f,
                barWidth,
                barHeight);
            EditorGUI.DrawRect(barRect, tierColor);
        }

        #endregion

        #region Chrome Painters

        /// <summary>
        /// Paints the card chrome for a foldable section: border rim,
        /// lighter body fill, darker header band. Call on
        /// <see cref="EventType.Repaint"/>.
        /// </summary>
        /// <param name="outerRect">Full section rect (header + body).</param>
        /// <param name="headerHeight">Height of the header band.</param>
        /// <param name="expanded">Whether the body is currently expanded.</param>
        /// <param name="outlined">If true, paints a 1px border rim.</param>
        /// <param name="foldedGutter">
        /// When folded, shows the lighter body as a gutter strip of
        /// this pixel height below the header. Zero produces a single
        /// pill shape with no visible body.
        /// </param>
        /// <param name="radius">Outer corner radius.</param>
        /// <param name="bgColor">Lighter body fill.</param>
        /// <param name="borderColor">Rim color when outlined.</param>
        /// <param name="headerBandColor">Darker band behind the header row.</param>
        public static void PaintSectionChrome(Rect outerRect,
            float headerHeight, bool expanded, bool outlined,
            float foldedGutter, float radius,
            Color bgColor, Color borderColor, Color headerBandColor,
            float borderThickness = 1f,
            bool drawHeaderSeparator = true)
        {
            float r = radius;
            float t = borderThickness;
            float innerR = Mathf.Max(0f, r - t);

            bool showLighterBody = expanded || foldedGutter > 0f;

            if (outlined)
            {
                DrawRoundedRectPerCorner(outerRect, borderColor,
                    topLeft: r, topRight: r,
                    bottomRight: r, bottomLeft: r);






                float bleedComp = r > 0f ? 0f : 0f;
                var inner = new Rect(outerRect.x + t, outerRect.y + t,
                    outerRect.width - 2f * t - bleedComp, outerRect.height - 2f * t - bleedComp);

                if (showLighterBody)
                {
                    DrawRoundedRectPerCorner(inner, bgColor,
                        topLeft: innerR, topRight: innerR,
                        bottomRight: innerR, bottomLeft: innerR);

                    var band = new Rect(inner.x, inner.y,
                        inner.width, headerHeight - t);
                    DrawRoundedRectPerCorner(band, headerBandColor,
                        topLeft: innerR, topRight: innerR,
                        bottomRight: 0f, bottomLeft: 0f);




                    if (drawHeaderSeparator)
                    {
                        var separator = new Rect(inner.x, band.yMax, inner.width, t);
                        EditorGUI.DrawRect(separator, borderColor);
                    }
                }
                else
                {
                    DrawRoundedRectPerCorner(inner, headerBandColor,
                        topLeft: innerR, topRight: innerR,
                        bottomRight: innerR, bottomLeft: innerR);
                }







                PaintEdgeCorrectionStrips(outerRect, borderColor, r, t);
            }
            else
            {
                if (showLighterBody)
                {
                    DrawRoundedRectPerCorner(outerRect, bgColor,
                        topLeft: r, topRight: r,
                        bottomRight: r, bottomLeft: r);
                    var band = new Rect(outerRect.x, outerRect.y,
                        outerRect.width, headerHeight);
                    DrawRoundedRectPerCorner(band, headerBandColor,
                        topLeft: r, topRight: r,
                        bottomRight: 0f, bottomLeft: 0f);
                }
                else
                {
                    var band = new Rect(outerRect.x, outerRect.y,
                        outerRect.width, headerHeight);
                    DrawRoundedRectPerCorner(band, headerBandColor,
                        topLeft: r, topRight: r,
                        bottomRight: r, bottomLeft: r);
                }
            }
        }














        static void PaintEdgeCorrectionStrips(Rect rect, Color borderColor, float radius,
            float thickness = 1f)
        {
            if (radius <= 0f) return;
            if (thickness <= 0f) return;

            var px = PixelAlignRect(rect);
            float r = radius;
            float t = thickness;
            EditorGUI.DrawRect(new Rect(px.x + r, px.y, px.width - 2f * r, t), borderColor);
            EditorGUI.DrawRect(new Rect(px.x + r, px.y + px.height - t, px.width - 2f * r, t), borderColor);
            EditorGUI.DrawRect(new Rect(px.x, px.y + r, t, px.height - 2f * r), borderColor);
            EditorGUI.DrawRect(new Rect(px.x + px.width - t, px.y + r, t, px.height - 2f * r), borderColor);
        }

        /// <summary>
        /// Paints a button's border + fill chrome. Hover and down
        /// states are picked from the mouse position and hot control.
        /// Call on <see cref="EventType.Repaint"/>.
        /// </summary>
        /// <param name="rect">Button rect.</param>
        /// <param name="bgNormal">Fill when neither hover nor down.</param>
        /// <param name="bgHover">Fill when mouse is over the rect.</param>
        /// <param name="bgDown">Fill when a hot control is active during hover.</param>
        /// <param name="border">Border color.</param>
        /// <param name="label">Text drawn centered over the chrome.</param>
        /// <param name="labelStyle">Label style. Use a cached style from <see cref="GetOrBuildStyle"/>.</param>
        /// <param name="radius">Corner radius.</param>
        /// <param name="borderThickness">Border thickness in pixels.</param>
        public static void PaintButtonChrome(Rect rect,
            Color bgNormal, Color bgHover, Color bgDown, Color border,
            string label, GUIStyle labelStyle,
            int radius = 3, float borderThickness = 1f,
            Color? disabledBorder = null)
        {



            bool hover = GUI.enabled && IsHovered(rect);
            if (Event.current.type != EventType.Repaint) return;

            bool down = hover && GUIUtility.hotControl != 0;

            var fill = down ? bgDown : (hover ? bgHover : bgNormal);



            var effectiveBorder = !GUI.enabled && disabledBorder.HasValue
                ? disabledBorder.Value : border;

            var outer = PixelAlignRectPreserveSize(rect);

            float r = radius;

            DrawRoundedRectPerCorner(outer, effectiveBorder,
                topLeft: r, topRight: r,
                bottomRight: r, bottomLeft: r);

            var innerRect = new Rect(
                outer.x + borderThickness, outer.y + borderThickness,
                outer.width  - borderThickness * 2f,
                outer.height - borderThickness * 2f);
            float innerR = Mathf.Max(0f, r - borderThickness);
            DrawRoundedRectPerCorner(innerRect, fill,
                topLeft: innerR, topRight: innerR,
                bottomRight: innerR, bottomLeft: innerR);





            if (r == 0f)
            {
                EditorGUI.DrawRect(new Rect(outer.x, outer.y, outer.width, 1f), effectiveBorder);
                EditorGUI.DrawRect(new Rect(outer.x, outer.y + outer.height - 1f, outer.width, 1f), effectiveBorder);
                EditorGUI.DrawRect(new Rect(outer.x, outer.y, 1f, outer.height), effectiveBorder);
                EditorGUI.DrawRect(new Rect(outer.x + outer.width - 1f, outer.y, 1f, outer.height), effectiveBorder);
            }
            else
            {
                EditorGUI.DrawRect(new Rect(outer.x + r, outer.y, outer.width - 2f * r, 1f), effectiveBorder);
                EditorGUI.DrawRect(new Rect(outer.x + r, outer.y + outer.height - 1f, outer.width - 2f * r, 1f), effectiveBorder);
                EditorGUI.DrawRect(new Rect(outer.x, outer.y + r, 1f, outer.height - 2f * r), effectiveBorder);
                EditorGUI.DrawRect(new Rect(outer.x + outer.width - 1f, outer.y + r, 1f, outer.height - 2f * r), effectiveBorder);
            }







            var contentRect = outer;
            if (IconGlyphResolver != null && !string.IsNullOrEmpty(label)
                && IconGlyphResolver(contentRect, label, labelStyle.normal.textColor))
                return;

            GUI.Label(contentRect, label, labelStyle);
        }

        /// <summary>
        /// Optional hook that lets a higher layer swap a themed button's glyph
        /// label for an editor icon. Given the button's chrome rect, its label
        /// text, and the label color, it returns true if it painted (the text
        /// draw is then skipped), or false to draw the label as text. FaceCue
        /// registers this to map ⚙ / ↻ / ✖ / ? onto icon assets. Null leaves
        /// every label as text.
        /// </summary>
        public static Func<Rect, string, Color, bool> IconGlyphResolver;

        /// <summary>The direction a themed arrow points.</summary>
        public enum ArrowDirection
        {
            /// <summary>An expanded foldout, or a control that opens a menu.</summary>
            Down,
            /// <summary>A collapsed foldout, or a menu row that opens a submenu.</summary>
            Right,
            /// <summary>Upward.</summary>
            Up,
            /// <summary>Leftward.</summary>
            Left,
        }

        /// <summary>
        /// Optional hook that lets a higher layer paint themed arrows from icon assets. Given a square
        /// rect sized to the arrow, the direction it points and its tint, it returns true if it painted,
        /// or false to fall back to the drawn glyph. FaceCue registers this to map each direction onto
        /// an icon. Null leaves every arrow as a glyph.
        /// </summary>
        public static Func<Rect, ArrowDirection, Color, bool> ArrowIconResolver;

        const string ArrowGlyph = "▼";

        /// <summary>
        /// Draws a themed arrow pointing in <paramref name="direction"/>, centered in <paramref name="rect"/>.
        /// </summary>
        /// <param name="rect">Slot the arrow centers in. The glyph fallback turns about this rect's center.</param>
        /// <param name="direction">Where the arrow points.</param>
        /// <param name="style">Supplies the tint, and through its font size the arrow's size. It should center its text.</param>
        /// <remarks>
        /// Every direction draws from one source at one size. <see cref="ArrowIconResolver"/> paints the
        /// icon for the direction in a square as wide as the font size, and when it declines, the
        /// down-pointing triangle is drawn turned to face the direction. Separate glyphs per direction
        /// are never used, since a font does not size its right, up and left triangles to match its down
        /// one. Repaint-only.
        /// </remarks>
        public static void DrawArrow(Rect rect, ArrowDirection direction, GUIStyle style)
        {
            if (style == null) return;
            if (Event.current == null || Event.current.type != EventType.Repaint) return;

            float side = style.fontSize > 0 ? style.fontSize : 12f;
            var square = new Rect(rect.center.x - side * 0.5f, rect.center.y - side * 0.5f, side, side);
            if (ArrowIconResolver != null && ArrowIconResolver(square, direction, style.normal.textColor))
                return;

            float angle = direction switch
            {
                ArrowDirection.Right => -90f,
                ArrowDirection.Up    => 180f,
                ArrowDirection.Left  => 90f,
                _                    => 0f,
            };
            if (angle == 0f)
            {
                GUI.Label(rect, ArrowGlyph, style);
                return;
            }

            Matrix4x4 saved = GUI.matrix;
            GUIUtility.RotateAroundPivot(angle, rect.center);
            GUI.Label(rect, ArrowGlyph, style);
            GUI.matrix = saved;
        }

        /// <summary>Draws a foldout arrow, pointing down when expanded and right when collapsed. See <see cref="DrawArrow"/>.</summary>
        /// <param name="rect">Slot the arrow centers in.</param>
        /// <param name="expanded">Foldout state.</param>
        /// <param name="style">Supplies the tint and the arrow's size.</param>
        public static void DrawFoldArrow(Rect rect, bool expanded, GUIStyle style)
            => DrawArrow(rect, expanded ? ArrowDirection.Down : ArrowDirection.Right, style);

        /// <summary>
        /// Paints a single segment's chrome inside a segmented row.
        /// Outermost corners round per the supplied radii, and shared
        /// edges between adjacent segments stay square. Call on
        /// <see cref="EventType.Repaint"/>.
        /// </summary>
        /// <param name="rect">Segment rect.</param>
        /// <param name="bgNormal">Normal fill.</param>
        /// <param name="bgHover">Hover fill.</param>
        /// <param name="bgDown">Down fill.</param>
        /// <param name="border">Border color.</param>
        /// <param name="label">Text centered over the segment.</param>
        /// <param name="labelStyle">Cached label style.</param>
        /// <param name="tl">Top-left radius.</param>
        /// <param name="tr">Top-right radius.</param>
        /// <param name="br">Bottom-right radius.</param>
        /// <param name="bl">Bottom-left radius.</param>
        /// <param name="borderThickness">Border thickness in pixels.</param>
        public static void PaintSegmentChrome(Rect rect,
            Color bgNormal, Color bgHover, Color bgDown, Color border,
            string label, GUIStyle labelStyle,
            float tl, float tr, float br, float bl,
            float borderThickness = 1f,
            Color? disabledBorder = null)
        {



            bool hover = GUI.enabled && IsHovered(rect);
            if (Event.current.type != EventType.Repaint) return;

            bool down = hover && GUIUtility.hotControl != 0;
            var fill = down ? bgDown : (hover ? bgHover : bgNormal);

            var effectiveBorder = !GUI.enabled && disabledBorder.HasValue
                ? disabledBorder.Value : border;





            var px = PixelAlignRect(rect);

            DrawRoundedRectPerCorner(px, effectiveBorder,
                topLeft: tl, topRight: tr,
                bottomRight: br, bottomLeft: bl);

            var inner = new Rect(
                px.x + borderThickness, px.y + borderThickness,
                px.width  - borderThickness * 2f,
                px.height - borderThickness * 2f);
            float itl = Mathf.Max(0f, tl - borderThickness);
            float itr = Mathf.Max(0f, tr - borderThickness);
            float ibr = Mathf.Max(0f, br - borderThickness);
            float ibl = Mathf.Max(0f, bl - borderThickness);
            DrawRoundedRectPerCorner(inner, fill,
                topLeft: itl, topRight: itr,
                bottomRight: ibr, bottomLeft: ibl);



            EditorGUI.DrawRect(
                new Rect(px.x + tl, px.y, px.width - tl - tr, 1f),
                effectiveBorder);
            EditorGUI.DrawRect(
                new Rect(px.x + bl, px.y + px.height - 1f,
                    px.width - bl - br, 1f),
                effectiveBorder);

            if (tl > 0f || bl > 0f)
            {
                EditorGUI.DrawRect(
                    new Rect(px.x, px.y + tl, 1f,
                        px.height - tl - bl),
                    effectiveBorder);
            }
            if (tr > 0f || br > 0f)
            {
                EditorGUI.DrawRect(
                    new Rect(px.x + px.width - 1f, px.y + tr, 1f,
                        px.height - tr - br),
                    effectiveBorder);
            }

            GUI.Label(px, label, labelStyle);
        }

        /// <summary>
        /// Paints the themed field chrome: border rim, inner fill, and a
        /// single-color symmetric inner shadow that fades from the top
        /// and bottom edges toward the field's interior. Call on
        /// <see cref="EventType.Repaint"/>.
        /// </summary>
        /// <param name="rect">Field rect.</param>
        /// <param name="bgColor">Inner fill color.</param>
        /// <param name="borderColor">Rim color.</param>
        /// <param name="insetShadowColor">Single shadow color. RGB defines the tint, alpha defines max strength at the edge.</param>
        /// <param name="insetGradientLevel">[0..1] scales both the alpha and the depth of the gradient. 0 = no shadow, 1 = full configured depth.</param>
        /// <param name="radius">Corner radius.</param>
        /// <param name="borderThickness">Rim thickness in pixels.</param>
        public static void PaintThemedFieldChrome(Rect rect,
            Color bgColor, Color borderColor,
            Color insetShadowColor, float insetGradientLevel,
            float radius = 3f, float borderThickness = 1f)
        {
            if (Event.current.type != EventType.Repaint) return;

            var px = PixelAlignRect(rect);


            DrawRoundedRectPerCorner(px, borderColor,
                topLeft: radius, topRight: radius,
                bottomRight: radius, bottomLeft: radius);





            float bleedComp = radius > 0f ? 0f : 0f;
            var inner = new Rect(
                px.x + borderThickness, px.y + borderThickness,
                px.width  - borderThickness * 2f - bleedComp,
                px.height - borderThickness * 2f - bleedComp);
            float innerR = Mathf.Max(0f, radius - borderThickness);
            DrawRoundedRectPerCorner(inner, bgColor,
                topLeft: innerR, topRight: innerR,
                bottomRight: innerR, bottomLeft: innerR);

            PaintEdgeCorrectionStrips(px, borderColor, radius, borderThickness);





            if (insetGradientLevel > 0f)
            {
                const float MAX_DEPTH = 4f;
                int depthInt = Mathf.Max(1, Mathf.RoundToInt(MAX_DEPTH * insetGradientLevel));
                for (int i = 0; i < depthInt; i++)
                {
                    float falloff = 1f - (i / (float)depthInt);
                    float alpha = insetShadowColor.a * insetGradientLevel * falloff;
                    var c = new Color(insetShadowColor.r, insetShadowColor.g, insetShadowColor.b, alpha);

                    EditorGUI.DrawRect(new Rect(inner.x, inner.y + i, inner.width, 1f), c);

                    EditorGUI.DrawRect(new Rect(inner.x, inner.y + inner.height - 1f - i, inner.width, 1f), c);
                }
            }
        }

        /// <summary>
        /// Paints the themed popup chrome: border rim + flat fill.
        /// Used by enum popups and string dropdowns. Call on
        /// <see cref="EventType.Repaint"/>.
        /// </summary>
        /// <param name="rect">Popup rect.</param>
        /// <param name="bgColor">Inner fill.</param>
        /// <param name="borderColor">Rim color.</param>
        /// <param name="radius">Corner radius.</param>
        public static void PaintThemedPopupChrome(Rect rect,
            Color bgColor, Color borderColor, float radius = 3f,
            float borderThickness = 1f)
        {
            if (Event.current.type != EventType.Repaint) return;

            float t = borderThickness;
            var px = PixelAlignRect(rect);
            DrawRoundedRectPerCorner(px, borderColor,
                topLeft: radius, topRight: radius,
                bottomRight: radius, bottomLeft: radius);




            float bleedComp = radius > 0f ? 0f : 0f;
            var inner = new Rect(
                px.x + t, px.y + t,
                px.width - 2f * t - bleedComp, px.height - 2f * t - bleedComp);
            float innerR = Mathf.Max(0f, radius - t);
            DrawRoundedRectPerCorner(inner, bgColor,
                topLeft: innerR, topRight: innerR,
                bottomRight: innerR, bottomLeft: innerR);

            PaintEdgeCorrectionStrips(px, borderColor, radius, t);
        }

        #endregion

        #region Structure

        /// <summary>
        /// Draws a top-level editor window header: big title, optional
        /// subtitle, accent hairline. Use once at the top of an
        /// inspector or editor window.
        /// </summary>
        /// <param name="title">Header title text.</param>
        /// <param name="subtitle">Italic subtitle below the hairline. Null or empty skips the subtitle row.</param>
        /// <param name="titleColor">Title text color.</param>
        /// <param name="titleFontSize">Title font size.</param>
        /// <param name="subtitleColor">Subtitle text color.</param>
        /// <param name="subtitleFontSize">Subtitle font size.</param>
        /// <param name="hairlineColor">Color of the 1px accent rule beneath the title.</param>
        /// <param name="topSpacing">Vertical space above the title.</param>
        /// <param name="belowTitleSpacing">Vertical space between hairline and subtitle.</param>
        /// <param name="belowSubtitleSpacing">Vertical space below the subtitle (or below the hairline when no subtitle).</param>
        /// <param name="hairlineHeight">Hairline thickness in pixels.</param>
        /// <param name="bold">When true, the title renders in bold, otherwise plain.</param>
        /// <param name="titleFont">Optional title font asset. Null uses editor default.</param>
        /// <param name="subtitleFont">Optional subtitle font asset.</param>
        /// <param name="subtitleVerticalPad">
        /// Extra vertical pad added to the subtitle row's content height. Accepts negatives to
        /// claw back IMGUI's <see cref="EditorGUIUtility.singleLineHeight"/> floor, which reserves
        /// ~18 px even when the wrapped subtitle is shorter.
        /// </param>
        public static void WindowHeader(string title, string subtitle,
            Color titleColor, int titleFontSize,
            Color subtitleColor, int subtitleFontSize,
            Color hairlineColor,
            float topSpacing = 4f,
            float belowTitleSpacing = 2f,
            float belowSubtitleSpacing = 6f,
            float hairlineHeight = 1f,
            bool bold = true,
            Font titleFont = null, Font subtitleFont = null,
            float subtitleVerticalPad = 0f)
        {
            GUILayout.Space(topSpacing);

            var titleStyle = GetOrBuildStyle(bold ? StyleBase.BoldLabel : StyleBase.Label,
                titleFontSize, titleColor,
                alignment: TextAnchor.MiddleLeft,
                font: titleFont,
                padL: 4, padR: 4, padT: 2, padB: 2);

            var titleRect = GUILayoutUtility.GetRect(
                RowContent(title), titleStyle,
                ExpandWidthOnly);
            GUI.Label(titleRect, title, titleStyle);

            var ruleRect = GUILayoutUtility.GetRect(
                0f, hairlineHeight,
                ExpandWidthOnly);
            if (Event.current.type == EventType.Repaint)
            {
                EditorGUI.DrawRect(ruleRect, hairlineColor);
            }

            GUILayout.Space(belowTitleSpacing);

            if (!string.IsNullOrEmpty(subtitle))
            {
                var subtitleStyle = GetOrBuildStyle(StyleBase.Label,
                    subtitleFontSize, subtitleColor,
                    fontStyle: FontStyle.Italic,
                    wordWrap: true,
                    font: subtitleFont,
                    padL: 4, padR: 4);

                if (Mathf.Approximately(subtitleVerticalPad, 0f))
                {
                    EditorGUILayout.LabelField(subtitle, subtitleStyle);
                }
                else
                {





                    var content = KeptContent(s_subtitleContent, subtitle);
                    float w = EditorGUIUtility.currentViewWidth;
                    float contentH = subtitleStyle.CalcHeight(content, w);
                    var rect = GUILayoutUtility.GetRect(0f, contentH,
                        FullWidthRow(contentH));
                    GUI.Label(rect, content, subtitleStyle);
                    GUILayout.Space(subtitleVerticalPad);
                }
            }

            GUILayout.Space(belowSubtitleSpacing);
        }

        /// <summary>
        /// Draws a title-bar style heading: bold accent-colored label,
        /// optional italic subtitle, optional accent hairline. Use to
        /// subdivide content within an inspector or window.
        /// </summary>
        /// <param name="title">Title text.</param>
        /// <param name="subtitle">Italic subtitle. Null or empty skips the subtitle row.</param>
        /// <param name="titleColor">Title text color.</param>
        /// <param name="titleFontSize">Title font size.</param>
        /// <param name="subtitleColor">Subtitle text color.</param>
        /// <param name="subtitleFontSize">Subtitle font size.</param>
        /// <param name="hairlineColor">Accent hairline color.</param>
        /// <param name="withLine">If true, paints a 1px hairline below the title.</param>
        /// <param name="topSpacing">Vertical space above the title.</param>
        /// <param name="hairlineHeight">Hairline thickness in pixels.</param>
        /// <param name="labelLeftInset">Horizontal inset applied to the title label's left edge (does not affect hairline).</param>
        /// <param name="labelRightInset">Horizontal inset applied to the title label's right edge (does not affect hairline).</param>
        /// <param name="hairlineLeftInset">Horizontal inset applied to the hairline's left edge (independent of label inset).</param>
        /// <param name="hairlineRightInset">Horizontal inset applied to the hairline's right edge (independent of label inset).</param>
        /// <param name="titleFont">Optional title font asset.</param>
        /// <param name="subtitleFont">Optional subtitle font asset.</param>
        public static void Title(string title, string subtitle,
            Color titleColor, int titleFontSize,
            Color subtitleColor, int subtitleFontSize,
            Color hairlineColor,
            bool withLine = true,
            float topSpacing = 3f,
            float hairlineHeight = 1f,
            bool bold = true,
            float labelLeftInset = 0f, float labelRightInset = 0f,
            float hairlineLeftInset = 0f, float hairlineRightInset = 0f,
            Font titleFont = null, Font subtitleFont = null)
        {
            GUILayout.Space(topSpacing);

            var titleStyle = GetOrBuildStyle(StyleBase.Label,
                titleFontSize, titleColor,
                fontStyle: bold ? FontStyle.Bold : FontStyle.Normal,
                alignment: TextAnchor.MiddleLeft,
                font: titleFont,
                padL: 4, padR: 4, padT: 2, padB: 2);



            GUILayout.BeginHorizontal();
            if (labelLeftInset > 0f) GUILayout.Space(labelLeftInset);
            var titleRect = GUILayoutUtility.GetRect(
                RowContent(title), titleStyle,
                ExpandWidthOnly);
            GUI.Label(titleRect, HeaderContent(title), titleStyle);
            if (labelRightInset > 0f) GUILayout.Space(labelRightInset);
            GUILayout.EndHorizontal();

            if (withLine)
            {
                GUILayout.BeginHorizontal();
                if (hairlineLeftInset > 0f) GUILayout.Space(hairlineLeftInset);
                var ruleRect = GUILayoutUtility.GetRect(
                    0f, hairlineHeight,
                    ExpandWidthOnly);
                if (hairlineRightInset > 0f) GUILayout.Space(hairlineRightInset);
                GUILayout.EndHorizontal();
                if (Event.current.type == EventType.Repaint)
                {
                    EditorGUI.DrawRect(ruleRect, hairlineColor);
                }
            }

            if (!string.IsNullOrEmpty(subtitle))
            {
                GUILayout.Space(1f);
                var subtitleStyle = GetOrBuildStyle(StyleBase.Label,
                    subtitleFontSize, subtitleColor,
                    fontStyle: FontStyle.Italic,
                    wordWrap: true,
                    font: subtitleFont,
                    padL: 4, padR: 4);
                GUILayout.BeginHorizontal();
                if (labelLeftInset > 0f) GUILayout.Space(labelLeftInset);
                EditorGUILayout.LabelField(subtitle, subtitleStyle);
                if (labelRightInset > 0f) GUILayout.Space(labelRightInset);
                GUILayout.EndHorizontal();
                GUILayout.Space(1f);
            }
            else if (withLine)
            {


                GUILayout.Space(3f);
            }
            else
            {
                GUILayout.Space(1f);
            }
        }

        /// <summary>
        /// Draws a foldable section card with a header band and
        /// expandable body. Body content is supplied via a callback.
        /// </summary>
        /// <param name="title">Header label text.</param>
        /// <param name="expanded">Expand state, toggled by clicking the header.</param>
        /// <param name="body">Callback invoked when expanded. Content is padded inside the card.</param>
        /// <param name="headerHeight">Header band height in pixels.</param>
        /// <param name="padX">Horizontal body padding.</param>
        /// <param name="padY">Vertical body padding.</param>
        /// <param name="outerSpacing">Vertical space above the card.</param>
        /// <param name="radius">Outer corner radius.</param>
        /// <param name="bgColor">Lighter body fill color.</param>
        /// <param name="borderColor">Rim color when <paramref name="outlined"/> is true.</param>
        /// <param name="headerBandColor">Darker band behind the header.</param>
        /// <param name="headerLabelColor">Header text color.</param>
        /// <param name="headerLabelFontSize">Header font size.</param>
        /// <param name="arrowColor">Foldout arrow glyph color.</param>
        /// <param name="arrowFontSize">Foldout arrow glyph font size.</param>
        /// <param name="outlined">If true, paints a 1px border rim.</param>
        /// <param name="foldedGutter">
        /// When folded, leaves this many pixels of lighter body
        /// visible below the header band. Zero produces a single
        /// pill shape.
        /// </param>
        /// <param name="foldoutArrowWidth">Width reserved for the foldout arrow.</param>
        /// <param name="headerFont">Optional header font asset.</param>
        /// <param name="arrowFont">Optional arrow font asset.</param>
        public static void Section(string title, ref bool expanded, Action body,
            float headerHeight,
            float headerPadL, float headerPadR,
            float contentPadL, float contentPadR,
            float outerSpacing,
            float radius,
            Color bgColor, Color borderColor, Color headerBandColor,
            Color headerLabelColor, int headerLabelFontSize,
            Color arrowColor, int arrowFontSize,
            bool outlined = true, float foldedGutter = 0f,
            float foldoutArrowWidth = 14f,
            Font headerFont = null, Font arrowFont = null,
            float contentTopSpacing = 0f,
            float contentBottomSpacing = 0f,
            float bottomSpacing = 0f,
            float borderThickness = 1f,
            bool drawHeaderSeparator = true)
        {
            GUILayout.Space(outerSpacing);

            var outerRect = EditorGUILayout.BeginVertical();

            if (Event.current.type == EventType.Repaint && outerRect.width > 1f)
            {
                PaintSectionChrome(outerRect, headerHeight, expanded,
                    outlined, foldedGutter, radius,
                    bgColor, borderColor, headerBandColor,
                    borderThickness,
                    drawHeaderSeparator);
            }

            var headerRect = GUILayoutUtility.GetRect(
                0f, headerHeight, ExpandWidthOnly);
            PaintSectionHeaderContent(headerRect, title, expanded, headerPadL, headerPadR,
                headerLabelColor, headerLabelFontSize,
                arrowColor, arrowFontSize,
                foldoutArrowWidth, headerFont, arrowFont);

            if (SectionHeaderClicked(headerRect))
            {
                expanded = !expanded;
            }

            if (expanded)
            {
                GUILayout.Space(contentTopSpacing);
                GUILayout.BeginHorizontal();
                GUILayout.Space(contentPadL);
                GUILayout.BeginVertical();




                try
                {
                    body?.Invoke();
                }
                catch (Exception e) when (!IsExitGUI(e))
                {
                    DrawBodyFailure(title, e);
                }
                finally
                {
                    GUILayout.EndVertical();
                    GUILayout.Space(contentPadR);
                    GUILayout.EndHorizontal();
                }







                GUILayout.Space(contentBottomSpacing + (outlined ? borderThickness : 0f));
            }
            else if (foldedGutter > 0f)
            {
                GUILayout.Space(foldedGutter);
            }

            EditorGUILayout.EndVertical();

            if (bottomSpacing > 0f) GUILayout.Space(bottomSpacing);
        }

        /// <summary>
        /// Variant of <see cref="Section"/> where the body is painted
        /// directly by the caller via a raw IMGUI rect callback.
        /// Useful when the body is a fixed-height custom layout rather
        /// than stacked rows.
        /// </summary>
        /// <param name="title">Header label.</param>
        /// <param name="expanded">Expand state.</param>
        /// <param name="paintBody">
        /// Callback receiving the padded body rect. Invoked only when
        /// expanded.
        /// </param>
        /// <param name="headerHeight">Header band height.</param>
        /// <param name="padX">Horizontal padding around body.</param>
        /// <param name="padY">Vertical padding around body.</param>
        /// <param name="outerSpacing">Vertical space above the card.</param>
        /// <param name="radius">Outer corner radius.</param>
        /// <param name="bgColor">Body fill color.</param>
        /// <param name="borderColor">Rim color.</param>
        /// <param name="headerBandColor">Header band color.</param>
        /// <param name="headerLabelColor">Header text color.</param>
        /// <param name="headerLabelFontSize">Header font size.</param>
        /// <param name="arrowColor">Foldout arrow color.</param>
        /// <param name="arrowFontSize">Arrow font size.</param>
        /// <param name="bodyMinHeight">Minimum body height when expanded.</param>
        /// <param name="outlined">Paint 1px rim.</param>
        /// <param name="foldedGutter">Folded-state gutter height.</param>
        /// <param name="foldoutArrowWidth">Arrow column width.</param>
        /// <param name="headerFont">Optional header font.</param>
        /// <param name="arrowFont">Optional arrow font.</param>
        public static void CustomSection(string title, ref bool expanded,
            Action<Rect> paintBody,
            float headerHeight,
            float headerPadL, float headerPadR,
            float contentPadL, float contentPadR,
            float outerSpacing,
            float radius,
            Color bgColor, Color borderColor, Color headerBandColor,
            Color headerLabelColor, int headerLabelFontSize,
            Color arrowColor, int arrowFontSize,
            float bodyMinHeight = 20f,
            bool outlined = true, float foldedGutter = 0f,
            float foldoutArrowWidth = 14f,
            Font headerFont = null, Font arrowFont = null,
            float contentTopSpacing = 0f,
            float contentBottomSpacing = 0f,
            float bottomSpacing = 0f,
            float borderThickness = 1f,
            bool drawHeaderSeparator = true)
        {
            GUILayout.Space(outerSpacing);

            var outerRect = EditorGUILayout.BeginVertical();

            if (Event.current.type == EventType.Repaint && outerRect.width > 1f)
            {
                PaintSectionChrome(outerRect, headerHeight, expanded,
                    outlined, foldedGutter, radius,
                    bgColor, borderColor, headerBandColor,
                    borderThickness,
                    drawHeaderSeparator);
            }

            var headerRect = GUILayoutUtility.GetRect(
                0f, headerHeight, ExpandWidthOnly);
            PaintSectionHeaderContent(headerRect, title, expanded, headerPadL, headerPadR,
                headerLabelColor, headerLabelFontSize,
                arrowColor, arrowFontSize,
                foldoutArrowWidth, headerFont, arrowFont);

            if (SectionHeaderClicked(headerRect))
            {
                expanded = !expanded;
            }

            if (expanded)
            {
                GUILayout.Space(contentTopSpacing);

                var bodyRect = GUILayoutUtility.GetRect(
                    0f, bodyMinHeight,
                    ExpandWidthOnly);
                var paddedBody = new Rect(
                    bodyRect.x + contentPadL,
                    bodyRect.y,
                    bodyRect.width - contentPadL - contentPadR,
                    bodyRect.height);

                paintBody?.Invoke(paddedBody);




                GUILayout.Space(contentBottomSpacing + (outlined ? borderThickness : 0f));
            }
            else if (foldedGutter > 0f)
            {
                GUILayout.Space(foldedGutter);
            }

            EditorGUILayout.EndVertical();

            if (bottomSpacing > 0f) GUILayout.Space(bottomSpacing);
        }

        /// <summary>
        /// Draws a rounded card with no header: bordered dark cluster
        /// around a group of rows. Good for visually grouping rows
        /// that don't need a title.
        /// </summary>
        /// <param name="body">Callback rendering the body rows.</param>
        /// <param name="padX">Horizontal body padding (left + right symmetric).</param>
        /// <param name="padTop">Vertical body padding above the body content.</param>
        /// <param name="padBottom">Vertical body padding below the body content.</param>
        /// <param name="outerSpacing">Vertical space above the card.</param>
        /// <param name="radius">Corner radius.</param>
        /// <param name="bgColor">Body fill color.</param>
        /// <param name="borderColor">Rim color when <paramref name="outlined"/> is true.</param>
        /// <param name="outlined">Paint 1px rim.</param>
        public static void HeadlessBox(Action body,
            float padX, float padTop, float padBottom, float outerSpacing, float radius,
            Color bgColor, Color borderColor,
            bool outlined = true,
            float borderThickness = 1f,
            Action<Rect> overlay = null)
        {
            GUILayout.Space(outerSpacing);

            var outerRect = EditorGUILayout.BeginVertical();

            if (Event.current.type == EventType.Repaint && outerRect.width > 1f)
            {
                if (outlined)
                {



                    var px = PixelAlignRect(outerRect);
                    DrawRoundedRectPerCorner(px, bgColor,
                        topLeft: radius, topRight: radius,
                        bottomRight: radius, bottomLeft: radius);
                    DrawRoundedRectBorder(px, borderColor, radius, borderThickness);
                }
                else
                {
                    DrawRoundedRectPerCorner(outerRect, bgColor,
                        topLeft: radius, topRight: radius,
                        bottomRight: radius, bottomLeft: radius);
                }
            }




            GUILayout.Space(padTop + (outlined ? borderThickness : 0f));
            GUILayout.BeginHorizontal();
            GUILayout.Space(padX);
            GUILayout.BeginVertical();
            try
            {
                body?.Invoke();
            }
            catch (Exception e) when (!IsExitGUI(e))
            {
                DrawBodyFailure("", e);
            }
            finally
            {
                GUILayout.EndVertical();
                GUILayout.Space(padX);
                GUILayout.EndHorizontal();
            }
            GUILayout.Space(padBottom + (outlined ? borderThickness : 0f));

            EditorGUILayout.EndVertical();
            overlay?.Invoke(outerRect);
        }

        /// <summary>
        /// Headless rounded card with independent left / right inner padding. The symmetric
        /// <see cref="HeadlessBox(Action,float,float,float,float,float,Color,Color,bool,float)"/> covers the
        /// common case. This overload is for boxes whose left and right insets differ.
        /// </summary>
        /// <param name="body">Content drawer, invoked inside the padded body column.</param>
        /// <param name="padLeft">Inner inset on the left, in pixels.</param>
        /// <param name="padRight">Inner inset on the right, in pixels.</param>
        /// <param name="padTop">Inner inset above the first body row.</param>
        /// <param name="padBottom">Inner inset below the last body row.</param>
        /// <param name="outerSpacing">Vertical space emitted above the card.</param>
        /// <param name="radius">Corner radius of the card.</param>
        /// <param name="bgColor">Card fill color.</param>
        /// <param name="borderColor">Card border color when outlined.</param>
        /// <param name="outlined">False paints a fill-only card with no rim.</param>
        /// <param name="borderThickness">Border rim thickness when outlined.</param>
        public static void HeadlessBox(Action body,
            float padLeft, float padRight, float padTop, float padBottom, float outerSpacing, float radius,
            Color bgColor, Color borderColor,
            bool outlined = true,
            float borderThickness = 1f)
        {
            GUILayout.Space(outerSpacing);

            var outerRect = EditorGUILayout.BeginVertical();

            if (Event.current.type == EventType.Repaint && outerRect.width > 1f)
            {
                if (outlined)
                {
                    var px = PixelAlignRect(outerRect);
                    DrawRoundedRectPerCorner(px, bgColor,
                        topLeft: radius, topRight: radius,
                        bottomRight: radius, bottomLeft: radius);
                    DrawRoundedRectBorder(px, borderColor, radius, borderThickness);
                }
                else
                {
                    DrawRoundedRectPerCorner(outerRect, bgColor,
                        topLeft: radius, topRight: radius,
                        bottomRight: radius, bottomLeft: radius);
                }
            }

            GUILayout.Space(padTop + (outlined ? borderThickness : 0f));
            GUILayout.BeginHorizontal();
            GUILayout.Space(padLeft);
            GUILayout.BeginVertical();
            try
            {
                body?.Invoke();
            }
            catch (Exception e) when (!IsExitGUI(e))
            {
                DrawBodyFailure("", e);
            }
            finally
            {
                GUILayout.EndVertical();
                GUILayout.Space(padRight);
                GUILayout.EndHorizontal();
            }
            GUILayout.Space(padBottom + (outlined ? borderThickness : 0f));

            EditorGUILayout.EndVertical();
        }









        [CinquesQuiffLunula(nameof(s_architraveSolera))] private const string s_saltireGraticuleShellac = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";

        internal static bool IsExitGUI(Exception e)
        {
            for (Exception cursor = e; cursor != null; cursor = cursor.InnerException)
                if (cursor is ExitGUIException) return true;
            return false;
        }



        static bool SectionHeaderClicked(Rect headerRect)
        {
            bool enabled = GUI.enabled;
            GUI.enabled = true;
            bool clicked = GUI.Button(headerRect, GUIContent.none, GUIStyle.none);
            GUI.enabled = enabled;
            return clicked;
        }

        static string s_lastBodyFailure;














        internal static void DrawBodyFailure(string title, Exception e)
        {
            string where = string.IsNullOrEmpty(title) ? "This section" : $"\"{title}\"";
            string message = $"{where} could not be drawn.\n{e.GetType().Name}: {e.Message}";

            EditorGUILayout.HelpBox(message, MessageType.Error);

            if (!string.Equals(s_lastBodyFailure, message, StringComparison.Ordinal))
            {
                s_lastBodyFailure = message;
                Debug.LogException(e);
            }
        }





        static string s_pendingHeaderTooltip;
        static readonly GUIContent s_headerContent = new GUIContent();

        /// <summary>
        /// Hands a tooltip to the header drawn by the next Title, Section or composite foldout call
        /// made inside the returned scope.
        /// </summary>
        /// <param name="tooltip">The header's tooltip. Null or empty draws the header without one.</param>
        /// <returns>A scope that withdraws the tooltip when disposed, whether or not a header took it.</returns>
        /// <remarks>
        /// Only the first header drawn inside the scope shows the tooltip, so wrap exactly one call.
        /// Use it for a header that stands for a serialized field, passing that field's tooltip, so the
        /// field's own text is what the header shows.
        /// </remarks>
        /// <example>
        /// <code>
        /// using (ThemedPrimitives.PendingHeaderTooltip(prop.tooltip))
        ///     ThemedPrimitives.Section(title, ref expanded, body);
        /// </code>
        /// </example>
        public static HeaderTooltipScope PendingHeaderTooltip(string tooltip) => new HeaderTooltipScope(tooltip);

        /// <summary>
        /// Scope returned by <see cref="PendingHeaderTooltip"/>. Disposing it withdraws the tooltip.
        /// </summary>
        public readonly struct HeaderTooltipScope : IDisposable
        {
            readonly string _previous;

            internal HeaderTooltipScope(string tooltip)
            {
                _previous = s_pendingHeaderTooltip;
                s_pendingHeaderTooltip = string.IsNullOrEmpty(tooltip) ? null : tooltip;
            }

            /// <summary>Withdraws the tooltip and restores whatever an enclosing scope had pending.</summary>
            public void Dispose() => s_pendingHeaderTooltip = _previous;
        }


        static Texture s_pendingHeaderIcon;

        /// <summary>
        /// Hands an icon to the header drawn by the next Section call made inside the returned scope, drawn just after
        /// the header's title.
        /// </summary>
        /// <param name="icon">The icon, such as a warning triangle saying the section holds warnings. Null draws none.</param>
        /// <returns>A scope that withdraws the icon when disposed, whether or not a header took it.</returns>
        /// <remarks>
        /// Only the first section header painted inside the scope shows the icon, so wrap exactly one call. A
        /// header that has no room left after its title draws no icon.
        /// </remarks>
        public static HeaderIconScope PendingHeaderIcon(Texture icon) => new HeaderIconScope(icon);

        /// <summary>
        /// Scope returned by <see cref="PendingHeaderIcon"/>. Disposing it withdraws the icon.
        /// </summary>
        public readonly struct HeaderIconScope : IDisposable
        {
            readonly Texture _previous;

            internal HeaderIconScope(Texture icon)
            {
                _previous = s_pendingHeaderIcon;
                s_pendingHeaderIcon = icon;
            }

            /// <summary>Withdraws the icon and restores whatever an enclosing scope had pending.</summary>
            public void Dispose() => s_pendingHeaderIcon = _previous;
        }



        static GUIContent HeaderContent(string title)
        {
            s_headerContent.text = title;
            s_headerContent.tooltip = s_pendingHeaderTooltip;
            s_pendingHeaderTooltip = null;
            return s_headerContent;
        }

        static void PaintSectionHeaderContent(Rect headerRect, string title,
            bool expanded, float headerPadL, float headerPadR,
            Color labelColor, int labelFontSize,
            Color arrowColor, int arrowFontSize,
            float foldoutArrowWidth,
            Font headerFont, Font arrowFont)
        {
            if (Event.current.type != EventType.Repaint) return;

            var arrowStyle = GetOrBuildStyle(StyleBase.Label,
                arrowFontSize, arrowColor,
                alignment: TextAnchor.MiddleCenter,
                font: arrowFont);

            var headerStyle = GetOrBuildStyle(StyleBase.BoldLabel,
                labelFontSize, labelColor,
                alignment: TextAnchor.MiddleLeft,
                font: headerFont);

            var arrowRect = new Rect(
                headerRect.x + headerPadL - 2f,
                headerRect.y,
                foldoutArrowWidth,
                headerRect.height);
            DrawFoldArrow(arrowRect, expanded, arrowStyle);

            var labelRect = new Rect(
                arrowRect.xMax + 4f,
                headerRect.y,
                headerRect.width - (arrowRect.xMax - headerRect.x) - headerPadR,
                headerRect.height);
            GUIContent content = HeaderContent(title);
            GUI.Label(labelRect, content, headerStyle);

            Texture icon = s_pendingHeaderIcon;
            s_pendingHeaderIcon = null;
            if (icon == null) return;
            float size = Mathf.Min(16f, headerRect.height - 4f);
            var iconRect = new Rect(labelRect.x + headerStyle.CalcSize(content).x + 4f,
                headerRect.y + (headerRect.height - size) * 0.5f, size, size);
            if (iconRect.xMax <= labelRect.xMax) GUI.DrawTexture(iconRect, icon, ScaleMode.ScaleToFit);
        }

        #endregion

        #region Leaf Chrome







        /// <summary>
        /// Scoped per-leaf chrome. Begin paints the override stripe, captures
        /// the selection-highlight key on left-click, intercepts right-click
        /// for apply/revert, and pushes bold + mixed-value scopes. Dispose
        /// pops those scopes and paints the disabled overlay on repaint when
        /// <see cref="GUI.enabled"/> is false.
        /// </summary>
        public struct LeafChromeScope : IDisposable
        {
            Rect _rowRect;
            Color _disabledOverlayColor;
            FontStyle _prevDrawerFontStyle;
            FontStyle _prevLabelFs, _prevTextFs, _prevNumFs, _prevPopupFs, _prevObjFs, _prevToggleFs;
            bool _prevMixed;
            bool _boldPushed;
            bool _mixedPushed;
            bool _paintDisabledOverlay;

            /// <summary>
            /// Enter the leaf chrome scope for an interactive row.
            /// </summary>
            /// <param name="rowRect">Hit rect for selection + right-click + disabled overlay.</param>
            /// <param name="prop">Bound property. Null is allowed for action-only rows (Button).</param>
            /// <param name="label">Row label, used in the apply/revert menu text.</param>
            /// <param name="prefabOverrideColor">Left-edge stripe color when prop overrides its prefab source.</param>
            /// <param name="disabledOverlayColor">Semi-transparent overlay painted over the row when disabled.</param>
            /// <param name="paintDisabledOverlay">
            /// When true (default), Dispose paints the overlay on disabled repaints.
            /// Button-like primitives pass false because their chrome painters
            /// already freeze to the normal fill when <see cref="GUI.enabled"/>
            /// is false, and the overlay would dim an already-muted visual.
            /// </param>
            /// <param name="overrideStripeWidth">
            /// Width of the override stripe painted when <c>prop.prefabOverride</c>
            /// is true. 0 disables the stripe.
            /// </param>
            /// <param name="overrideStripeGap">
            /// Blank gap between the stripe and the tier bar, achieved by
            /// shifting the stripe LEFT of <paramref name="rowRect"/>.x. 0
            /// keeps the stripe flush against the tier. Positive values
            /// draw into the inspector's left-side gutter.
            /// </param>
            /// <param name="overrideRowIndent">
            /// Indent applied to the entire row (stripe + tier + content) so
            /// the stripe sits at <c>rowRect.x + indent</c> instead of
            /// <c>rowRect.x</c>. Combines additively with
            /// <paramref name="overrideStripeGap"/>.
            /// </param>
            /// <param name="paintOverrideStripe">
            /// When true (default), the stripe is painted for a leaf-row. Button-like
            /// primitives pass false and handle override visualization via their own
            /// border swap / outer outline instead.
            /// </param>
            public static LeafChromeScope Begin(Rect rowRect,
                SerializedProperty prop, string label,
                Color prefabOverrideColor, Color disabledOverlayColor,
                bool paintDisabledOverlay = true,
                float overrideStripeWidth = 2f,
                float overrideStripeHeightPct = 1f,
                float overrideStripeGap = 0f,
                float overrideRowIndent = 0f,
                bool paintOverrideStripe = true)
            {
                var s = default(LeafChromeScope);
                s._rowRect = rowRect;
                s._disabledOverlayColor = disabledOverlayColor;
                s._paintDisabledOverlay = paintDisabledOverlay;

                if (prop != null)
                {


                    if (Event.current.type == EventType.MouseDown && Event.current.button == 0
                        && rowRect.Contains(Event.current.mousePosition))
                    {
                        SelectRow(prop);
                    }

                    if (paintOverrideStripe && overrideStripeWidth > 0f
                        && prop.prefabOverride)
                    {



                        float h = rowRect.height * Mathf.Clamp01(overrideStripeHeightPct);
                        var stripe = new Rect(
                            rowRect.x + overrideRowIndent - overrideStripeGap,
                            rowRect.y + (rowRect.height - h) * 0.5f,
                            overrideStripeWidth, h);
                        EditorGUI.DrawRect(stripe, prefabOverrideColor);
                    }






                    EditorPropertyContextMenu.Handle(rowRect, prop);

                    s._prevMixed = EditorGUI.showMixedValue;
                    EditorGUI.showMixedValue = prop.hasMultipleDifferentValues;
                    s._mixedPushed = true;

                    if (prop.prefabOverride)
                    {
                        s._prevDrawerFontStyle = DrawerOverrideFontStyle;
                        s._prevLabelFs  = EditorStyles.label.fontStyle;
                        s._prevTextFs   = EditorStyles.textField.fontStyle;
                        s._prevNumFs    = EditorStyles.numberField.fontStyle;
                        s._prevPopupFs  = EditorStyles.popup.fontStyle;
                        s._prevObjFs    = EditorStyles.objectField.fontStyle;
                        s._prevToggleFs = EditorStyles.toggle.fontStyle;

                        DrawerOverrideFontStyle             = FontStyle.Bold;
                        EditorStyles.label.fontStyle        = FontStyle.Bold;
                        EditorStyles.textField.fontStyle    = FontStyle.Bold;
                        EditorStyles.numberField.fontStyle  = FontStyle.Bold;
                        EditorStyles.popup.fontStyle        = FontStyle.Bold;
                        EditorStyles.objectField.fontStyle  = FontStyle.Bold;
                        EditorStyles.toggle.fontStyle       = FontStyle.Bold;
                        s._boldPushed = true;
                    }
                }

                return s;
            }

            /// <summary>
            /// Pops the pushed scopes and paints the disabled overlay on
            /// repaint when <see cref="GUI.enabled"/> is false.
            /// </summary>
            public void Dispose()
            {
                if (_boldPushed)
                {
                    DrawerOverrideFontStyle             = _prevDrawerFontStyle;
                    EditorStyles.label.fontStyle        = _prevLabelFs;
                    EditorStyles.textField.fontStyle    = _prevTextFs;
                    EditorStyles.numberField.fontStyle  = _prevNumFs;
                    EditorStyles.popup.fontStyle        = _prevPopupFs;
                    EditorStyles.objectField.fontStyle  = _prevObjFs;
                    EditorStyles.toggle.fontStyle       = _prevToggleFs;
                }
                if (_mixedPushed)
                {
                    EditorGUI.showMixedValue = _prevMixed;
                }
                if (_paintDisabledOverlay
                    && !GUI.enabled && Event.current.type == EventType.Repaint)
                {
                    EditorGUI.DrawRect(_rowRect, _disabledOverlayColor);
                }
            }
        }

        /// <summary>
        /// Resolves the effective label color for a leaf row given the
        /// disabled state and the row's current selection state. Callers
        /// (Field, DropdownField, SegmentedRowField) pass three theme colors
        /// and get back the one to paint with.
        /// </summary>
        public static Color ResolveLeafLabelColor(SerializedProperty prop,
            Color labelColor, Color selectedLabelColor, Color disabledLabelColor)
        {
            if (!GUI.enabled) return disabledLabelColor;
            if (prop == null) return labelColor;
            return IsSelectedRow(prop) ? selectedLabelColor : labelColor;
        }

        /// <summary>
        /// Returns <see cref="FontStyle.Bold"/> when the property overrides
        /// its prefab source, otherwise <see cref="FontStyle.Normal"/>. Used
        /// by row primitives that paint their label before entering the bold
        /// scope, so the explicit value wins over the dispatch-scope default.
        /// </summary>
        public static FontStyle ResolveLeafLabelFontStyle(SerializedProperty prop)
            => prop != null && prop.prefabOverride ? FontStyle.Bold : FontStyle.Normal;

        /// <summary>
        /// Returns the effective border color for a leaf row given the row's
        /// current selection state. When the row is the most recently
        /// left-clicked one (same key the label color uses), returns
        /// <paramref name="selectionBorder"/>, otherwise returns
        /// <paramref name="borderColor"/>. Pairs with
        /// <see cref="ResolveLeafLabelColor"/> so the chrome border lights up
        /// blue at the same moment the label lights up gold.
        /// </summary>
        public static Color ResolveLeafBorderColor(SerializedProperty prop,
            Color borderColor, Color selectionBorder)
        {
            if (prop == null) return borderColor;
            return IsSelectedRow(prop) ? selectionBorder : borderColor;
        }

        #endregion

        #region Buttons

        /// <summary>
        /// Draws a flat themed button with hover + down states.
        /// </summary>
        /// <param name="label">Button text.</param>
        /// <param name="onClick">Invoked on click. Null is allowed.</param>
        /// <param name="height">Button height in pixels.</param>
        /// <param name="radius">Corner radius.</param>
        /// <param name="borderThickness">Border thickness in pixels.</param>
        /// <param name="bgColor">Normal fill.</param>
        /// <param name="bgHoverColor">Hover fill.</param>
        /// <param name="bgDownColor">Active-click fill.</param>
        /// <param name="borderColor">Border color.</param>
        /// <param name="labelColor">Label text color.</param>
        /// <param name="labelFontSize">Label font size, or 0 for inherited.</param>
        /// <param name="labelFont">Optional label font.</param>
        public static void Button(string label, Action onClick,
            float height, int radius, float borderThickness,
            Color bgColor, Color bgHoverColor, Color bgDownColor, Color borderColor,
            Color labelColor, Color disabledOverlayColor, Color disabledBorderColor,
            float verticalGutter = 0f, float horizontalIndent = 0f,
            int labelFontSize = 0,
            Font labelFont = null)
        {


            var rect = GUILayoutUtility.GetRect(
                GUIContent.none, GUIStyle.none,
                FullWidthRow(height + verticalGutter * 2f));
            Button(rect, label, onClick, height, radius, borderThickness,
                bgColor, bgHoverColor, bgDownColor, borderColor,
                labelColor, disabledOverlayColor, disabledBorderColor,
                verticalGutter, horizontalIndent,
                labelFontSize, labelFont);
        }

        /// <summary>
        /// GUILayout variant of <see cref="Drawers.Rect.SquareButton"/>.
        /// Allocates a fixed size×size rect via <c>GUILayoutUtility.GetRect</c>
        /// and forwards to the rect path. Use for inline icon buttons inside
        /// a horizontal row.
        /// </summary>
        public static void SquareButton(GUIContent content, Action onClick,
            float size, int radius, float borderThickness,
            Color bgColor, Color bgHoverColor, Color bgDownColor, Color borderColor,
            Color labelColor, Color disabledOverlayColor, Color disabledBorderColor,
            float verticalGutter = 0f,
            int labelFontSize = 0, Font labelFont = null)
        {
            float reservedHeight = size + verticalGutter * 2f;
            var rect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                GUILayout.Width(size), GUILayout.Height(reservedHeight));
            SquareButton(rect, content, onClick,
                size, radius, borderThickness,
                bgColor, bgHoverColor, bgDownColor, borderColor,
                labelColor, disabledOverlayColor, disabledBorderColor,
                verticalGutter,
                labelFontSize, labelFont);
        }

        /// <summary>
        /// Draws a dynamic-label toggle button that flips between two
        /// labels based on the bound boolean property. Off-state uses
        /// neutral fill, on-state uses accent fill.
        /// </summary>
        /// <param name="prop">Boolean <see cref="SerializedProperty"/>.</param>
        /// <param name="onLabel">Label when property is true.</param>
        /// <param name="offLabel">Label when property is false.</param>
        /// <param name="height">Button height.</param>
        /// <param name="radius">Corner radius.</param>
        /// <param name="borderThickness">Border thickness.</param>
        /// <param name="offBg">Off-state normal fill.</param>
        /// <param name="offBgHover">Off-state hover fill.</param>
        /// <param name="offBgDown">Off-state down fill.</param>
        /// <param name="offBorder">Off-state border.</param>
        /// <param name="offLabelColor">Off-state label color.</param>
        /// <param name="onBg">On-state normal fill.</param>
        /// <param name="onBgHover">On-state hover fill.</param>
        /// <param name="onBgDown">On-state down fill.</param>
        /// <param name="onBorder">On-state border.</param>
        /// <param name="onLabelColor">On-state label color.</param>
        /// <param name="labelFontSize">Label font size, or 0 for inherited.</param>
        /// <param name="labelFont">Optional label font.</param>
        public static void ToggleButton(SerializedProperty prop,
            string onLabel, string offLabel,
            float height, int radius, float borderThickness,
            Color offBg, Color offBgHover, Color offBgDown, Color offBorder, Color offLabelColor,
            Color onBg, Color onBgHover, Color onBgDown, Color onBorder, Color onLabelColor,
            Color prefabOverrideColor, Color disabledOverlayColor, Color disabledBorderColor,
            bool overrideReplaceBorder = true,
            bool overrideTopStripe = false, bool overrideBottomStripe = false,
            float overrideStripeThickness = 0f, float overrideStripeWidthPct = 1f,
            float verticalGutter = 0f, float horizontalIndent = 0f,
            int labelFontSize = 0, Font labelFont = null)
        {



            var rect = GUILayoutUtility.GetRect(
                GUIContent.none, GUIStyle.none,
                FullWidthRow(height + verticalGutter * 2f));

            ToggleButtonAt(rect, prop, onLabel, offLabel,
                radius, borderThickness,
                offBg, offBgHover, offBgDown, offBorder, offLabelColor,
                onBg, onBgHover, onBgDown, onBorder, onLabelColor,
                prefabOverrideColor, disabledOverlayColor, disabledBorderColor,
                overrideReplaceBorder,
                overrideTopStripe, overrideBottomStripe,
                overrideStripeThickness, overrideStripeWidthPct,
                verticalGutter, horizontalIndent,
                labelFontSize, labelFont);
        }

        /// <summary>
        /// Rect-based variant of <see cref="ToggleButton"/> for custom
        /// layouts (horizontal pairs, grids, etc.) where the caller
        /// allocates the rect.
        /// </summary>
        /// <param name="rect">Button rect.</param>
        /// <param name="prop">Boolean <see cref="SerializedProperty"/>.</param>
        /// <param name="onLabel">On-state label.</param>
        /// <param name="offLabel">Off-state label.</param>
        /// <param name="radius">Corner radius.</param>
        /// <param name="borderThickness">Border thickness.</param>
        /// <param name="offBg">Off-state normal fill.</param>
        /// <param name="offBgHover">Off-state hover fill.</param>
        /// <param name="offBgDown">Off-state down fill.</param>
        /// <param name="offBorder">Off-state border.</param>
        /// <param name="offLabelColor">Off-state label color.</param>
        /// <param name="onBg">On-state normal fill.</param>
        /// <param name="onBgHover">On-state hover fill.</param>
        /// <param name="onBgDown">On-state down fill.</param>
        /// <param name="onBorder">On-state border.</param>
        /// <param name="onLabelColor">On-state label color.</param>
        /// <param name="labelFontSize">Label font size.</param>
        /// <param name="labelFont">Optional label font.</param>
        public static void ToggleButtonAt(Rect rect, SerializedProperty prop,
            string onLabel, string offLabel,
            int radius, float borderThickness,
            Color offBg, Color offBgHover, Color offBgDown, Color offBorder, Color offLabelColor,
            Color onBg, Color onBgHover, Color onBgDown, Color onBorder, Color onLabelColor,
            Color prefabOverrideColor, Color disabledOverlayColor, Color disabledBorderColor,
            bool overrideReplaceBorder = true,
            bool overrideTopStripe = false, bool overrideBottomStripe = false,
            float overrideStripeThickness = 0f, float overrideStripeWidthPct = 1f,
            float verticalGutter = 0f, float horizontalIndent = 0f,
            int labelFontSize = 0, Font labelFont = null)
        {
            bool on = prop.boolValue;
            var label = on ? onLabel : offLabel;

            var bg      = on ? onBg       : offBg;
            var bgHover = on ? onBgHover  : offBgHover;
            var bgDown  = on ? onBgDown   : offBgDown;
            var border  = on ? onBorder   : offBorder;
            var textColor = on ? onLabelColor : offLabelColor;




            var chromeRect = new Rect(
                rect.x + horizontalIndent,
                rect.y + verticalGutter,
                rect.width - horizontalIndent * 2f,
                rect.height - verticalGutter * 2f);




            using var _ = LeafChromeScope.Begin(chromeRect, prop, label,
                prefabOverrideColor, disabledOverlayColor,
                paintDisabledOverlay: false,
                paintOverrideStripe: false);



            var style = GetOrBuildStyle(StyleBase.Label,
                labelFontSize, textColor,
                alignment: TextAnchor.MiddleCenter,
                font: labelFont);





            bool overriding = prop.prefabOverride;
            bool paintAnyStripe = overriding
                && (overrideTopStripe || overrideBottomStripe)
                && overrideStripeThickness > 0f
                && overrideStripeWidthPct > 0f
                && Event.current.type == EventType.Repaint;

            if (paintAnyStripe)
            {


                float bx  = Mathf.Round(chromeRect.x);
                float brx = Mathf.Round(chromeRect.xMax);
                float by  = Mathf.Round(chromeRect.y);
                float bry = Mathf.Round(chromeRect.yMax);

                float pct = Mathf.Clamp01(overrideStripeWidthPct);
                float fullW = brx - bx;
                float stripeW = fullW * pct;
                float stripeX = bx + (fullW - stripeW) * 0.5f;
                float t = overrideStripeThickness;

                if (overrideTopStripe)
                    EditorGUI.DrawRect(new Rect(stripeX, by - t, stripeW, t), prefabOverrideColor);
                if (overrideBottomStripe)
                    EditorGUI.DrawRect(new Rect(stripeX, bry, stripeW, t), prefabOverrideColor);
            }

            var effectiveBorder = overriding && overrideReplaceBorder
                ? prefabOverrideColor : border;

            PaintButtonChrome(chromeRect, bg, bgHover, bgDown, effectiveBorder,
                label, style, radius, borderThickness,
                disabledBorder: disabledBorderColor);

            if (GUI.Button(chromeRect, GUIContent.none, GUIStyle.none))
            {
                prop.boolValue = !prop.boolValue;
            }
        }

        /// <summary>
        /// Action-backed variant of <see cref="ToggleButton(SerializedProperty, string, string, float, int, float, Color, Color, Color, Color, Color, Color, Color, Color, Color, Color, Color, Color, int, Font)"/>
        /// for state that has no <see cref="SerializedProperty"/> (e.g. fields
        /// marked <c>NonSerialized</c>). No prefab override chrome.
        /// </summary>
        /// <param name="onLabel">Label when getter returns true.</param>
        /// <param name="offLabel">Label when getter returns false.</param>
        /// <param name="getter">Reads current state.</param>
        /// <param name="setter">Writes new state on click.</param>
        public static void ToggleButton(
            string onLabel, string offLabel,
            Func<bool> getter, Action<bool> setter,
            float height, int radius, float borderThickness,
            Color offBg, Color offBgHover, Color offBgDown, Color offBorder, Color offLabelColor,
            Color onBg, Color onBgHover, Color onBgDown, Color onBorder, Color onLabelColor,
            Color disabledOverlayColor, Color disabledBorderColor,
            float verticalGutter = 0f, float horizontalIndent = 0f,
            int labelFontSize = 0, Font labelFont = null,
            float width = 0f)
        {


            var widthOption = width > 0f
                ? GUILayout.Width(width)
                : GUILayout.ExpandWidth(true);
            var rect = GUILayoutUtility.GetRect(
                GUIContent.none, GUIStyle.none,
                GUILayout.Height(height + verticalGutter * 2f),
                widthOption);

            ToggleButtonAt(rect, onLabel, offLabel, getter, setter,
                radius, borderThickness,
                offBg, offBgHover, offBgDown, offBorder, offLabelColor,
                onBg, onBgHover, onBgDown, onBorder, onLabelColor,
                disabledOverlayColor, disabledBorderColor,
                verticalGutter, horizontalIndent,
                labelFontSize, labelFont);
        }

        /// <summary>
        /// Rect-based action-backed toggle. Terminal implementation for the
        /// non-prop toggle family. Still gets the disabled overlay pass via
        /// <see cref="LeafChromeScope"/>. No prop means no override stripe,
        /// no right-click menu, no bold scope.
        /// </summary>
        public static void ToggleButtonAt(Rect rect,
            string onLabel, string offLabel,
            Func<bool> getter, Action<bool> setter,
            int radius, float borderThickness,
            Color offBg, Color offBgHover, Color offBgDown, Color offBorder, Color offLabelColor,
            Color onBg, Color onBgHover, Color onBgDown, Color onBorder, Color onLabelColor,
            Color disabledOverlayColor, Color disabledBorderColor,
            float verticalGutter = 0f, float horizontalIndent = 0f,
            int labelFontSize = 0, Font labelFont = null)
        {
            bool on = getter();
            var label = on ? onLabel : offLabel;

            var bg      = on ? onBg       : offBg;
            var bgHover = on ? onBgHover  : offBgHover;
            var bgDown  = on ? onBgDown   : offBgDown;
            var border  = on ? onBorder   : offBorder;
            var textColor = on ? onLabelColor : offLabelColor;

            var chromeRect = new Rect(
                rect.x + horizontalIndent,
                rect.y + verticalGutter,
                rect.width - horizontalIndent * 2f,
                rect.height - verticalGutter * 2f);

            using var _ = LeafChromeScope.Begin(chromeRect, null, label,
                default, disabledOverlayColor,
                paintDisabledOverlay: false);

            var style = GetOrBuildStyle(StyleBase.Label,
                labelFontSize, textColor,
                alignment: TextAnchor.MiddleCenter,
                font: labelFont);

            PaintButtonChrome(chromeRect, bg, bgHover, bgDown, border,
                label, style, radius, borderThickness,
                disabledBorder: disabledBorderColor);

            if (GUI.Button(chromeRect, GUIContent.none, GUIStyle.none))
            {
                setter(!on);
            }
        }

        #endregion

        #region Fields

        /// <summary>
        /// Draws a row where a mutually-exclusive enum is rendered as
        /// a segmented toggle group. Segments adjoin (no gap), and only
        /// the outer corners round so the group reads as one control.
        /// </summary>
        /// <param name="enumProp">Enum <see cref="SerializedProperty"/>.</param>
        /// <param name="label">Row label.</param>
        /// <param name="tierBarColor">Tier indicator color.</param>
        /// <param name="tierBarWidth">Tier bar width.</param>
        /// <param name="tierBarGap">Gap between tier bar and row content.</param>
        /// <param name="rowVerticalPadding">Top/bottom row padding.</param>
        /// <param name="fieldHeightPad">Extra pixels beyond single line height.</param>
        /// <param name="labelColor">Label text color.</param>
        /// <param name="labelFontSize">Label font size.</param>
        /// <param name="segmentRadius">Outer corner radius on the end segments.</param>
        /// <param name="segmentBorderThickness">Segment border thickness.</param>
        /// <param name="offBg">Off-state segment fill.</param>
        /// <param name="offBgHover">Off-state hover fill.</param>
        /// <param name="offBgDown">Off-state down fill.</param>
        /// <param name="offBorder">Off-state border.</param>
        /// <param name="offLabelColor">Off-state label color.</param>
        /// <param name="onBg">On-state segment fill.</param>
        /// <param name="onBgHover">On-state hover fill.</param>
        /// <param name="onBgDown">On-state down fill.</param>
        /// <param name="onBorder">On-state border.</param>
        /// <param name="onLabelColor">On-state label color.</param>
        /// <param name="segmentLabelFontSize">Segment label font size.</param>
        /// <param name="labelFont">Optional row label font.</param>
        /// <param name="segmentLabelFont">Optional segment label font.</param>
        public static void SegmentedRowField(SerializedProperty enumProp, string label,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding, float fieldHeightPad,
            Color labelColor, int labelFontSize,
            int segmentRadius, float segmentBorderThickness,
            Color offBg, Color offBgHover, Color offBgDown, Color offBorder, Color offLabelColor,
            Color onBg, Color onBgHover, Color onBgDown, Color onBorder, Color onLabelColor,
            Color prefabOverrideColor, float prefabOverrideStripeWidth,
            float prefabOverrideStripeHeightPct,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor, Color disabledBorderColor,
            Color selectionBorder,
            Color selectedLabelColor, Color disabledLabelColor,
            int segmentLabelFontSize = 0,
            Font labelFont = null, Font segmentLabelFont = null,
            IReadOnlyList<(int ordinal, string label)> segments = null)
        {



            float rowHeight = SegmentedRowFieldHeight(fieldHeightPad, rowVerticalPadding);
            var rowRect = GUILayoutUtility.GetRect(
                GUIContent.none, GUIStyle.none,
                FullWidthRow(rowHeight));
            SegmentedRowField(rowRect, enumProp, label,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding, fieldHeightPad,
                labelColor, labelFontSize,
                segmentRadius, segmentBorderThickness,
                offBg, offBgHover, offBgDown, offBorder, offLabelColor,
                onBg, onBgHover, onBgDown, onBorder, onLabelColor,
                prefabOverrideColor, prefabOverrideStripeWidth,
                prefabOverrideStripeHeightPct,
                prefabOverrideStripeGap, prefabOverrideRowIndent,
                disabledOverlayColor, disabledBorderColor,
                selectionBorder,
                selectedLabelColor, disabledLabelColor,
                segmentLabelFontSize, labelFont, segmentLabelFont,
                segments);
        }

        /// <summary>
        /// Draws a themed dropdown row: tier bar, label, string
        /// dropdown sourced from a provided option list. The string
        /// value of the property is matched against the option list
        /// to pick the current selection. Selecting a new option
        /// writes its string into the property.
        /// </summary>
        /// <param name="prop">String-typed <see cref="SerializedProperty"/>.</param>
        /// <param name="label">Row label.</param>
        /// <param name="options">Option list.</param>
        /// <param name="tierBarColor">Tier indicator color.</param>
        /// <param name="tierBarWidth">Tier bar width.</param>
        /// <param name="tierBarGap">Gap between tier bar and row content.</param>
        /// <param name="rowVerticalPadding">Top/bottom row padding.</param>
        /// <param name="labelColor">Label text color.</param>
        /// <param name="labelFontSize">Label font size.</param>
        /// <param name="popupBg">Popup chrome fill.</param>
        /// <param name="popupBorder">Popup chrome border.</param>
        /// <param name="popupRadius">Popup corner radius.</param>
        /// <param name="popupLabelColor">Selected-value text color.</param>
        /// <param name="arrowColor">Arrow glyph color.</param>
        /// <param name="arrowFontSize">Arrow glyph font size.</param>
        /// <param name="popupWindowBg">Dropdown window fill.</param>
        /// <param name="popupWindowBorder">Dropdown window border.</param>
        /// <param name="popupHoverColor">Dropdown row hover fill.</param>
        /// <param name="popupSelectionColor">Dropdown current-selection fill.</param>
        /// <param name="labelFont">Optional row label font.</param>
        /// <param name="popupFont">Optional popup label font.</param>
        /// <param name="arrowFont">Optional arrow font.</param>
        public static void DropdownField(SerializedProperty prop, string label,
            IReadOnlyList<string> options,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding,
            Color labelColor, int labelFontSize,
            Color popupBg, Color popupBorder, float popupRadius,
            Color popupLabelColor, Color arrowColor, int arrowFontSize,
            Color popupWindowBg, Color popupWindowBorder,
            Color popupHoverColor, Color popupSelectionColor,
            Color selectionBorder,
            Color prefabOverrideColor, float prefabOverrideStripeWidth,
            float prefabOverrideStripeHeightPct,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor,
            Color selectedLabelColor, Color disabledLabelColor,
            Font labelFont = null, Font popupFont = null, Font arrowFont = null,
            float popupBorderThickness = 1f)
        {



            float rowHeight = DropdownFieldHeight(rowVerticalPadding);
            var rowRect = GUILayoutUtility.GetRect(
                GUIContent.none, GUIStyle.none,
                FullWidthRow(rowHeight));
            DropdownField(rowRect, prop, label, options,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding,
                labelColor, labelFontSize,
                popupBg, popupBorder, popupRadius,
                popupLabelColor, arrowColor, arrowFontSize,
                popupWindowBg, popupWindowBorder,
                popupHoverColor, popupSelectionColor,
                selectionBorder,
                prefabOverrideColor, prefabOverrideStripeWidth,
                prefabOverrideStripeHeightPct,
                prefabOverrideStripeGap, prefabOverrideRowIndent,
                disabledOverlayColor,
                selectedLabelColor, disabledLabelColor,
                labelFont, popupFont, arrowFont,
                popupBorderThickness);
        }

        /// <summary>
        /// GUILayout enum dropdown with caller-supplied segments (ordinal +
        /// label). Stores the picked segment's ordinal in
        /// <see cref="SerializedProperty.enumValueIndex"/>. Use when an enum
        /// has too many values for a segmented row, or when the inspector
        /// should display only a subset of values.
        /// </summary>
        public static void EnumDropdownField(SerializedProperty enumProp, string label,
            IReadOnlyList<(int ordinal, string label)> segments,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding,
            Color labelColor, int labelFontSize,
            Color popupBg, Color popupBorder, float popupRadius,
            Color popupLabelColor, Color arrowColor, int arrowFontSize,
            Color popupWindowBg, Color popupWindowBorder,
            Color popupHoverColor, Color popupSelectionColor,
            Color selectionBorder,
            Color prefabOverrideColor, float prefabOverrideStripeWidth,
            float prefabOverrideStripeHeightPct,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor,
            Color selectedLabelColor, Color disabledLabelColor,
            Font labelFont = null, Font popupFont = null, Font arrowFont = null,
            float popupBorderThickness = 1f)
        {
            float rowHeight = DropdownFieldHeight(rowVerticalPadding);
            var rowRect = GUILayoutUtility.GetRect(
                GUIContent.none, GUIStyle.none,
                FullWidthRow(rowHeight));
            EnumDropdownField(rowRect, enumProp, label, segments,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding,
                labelColor, labelFontSize,
                popupBg, popupBorder, popupRadius,
                popupLabelColor, arrowColor, arrowFontSize,
                popupWindowBg, popupWindowBorder,
                popupHoverColor, popupSelectionColor,
                selectionBorder,
                prefabOverrideColor, prefabOverrideStripeWidth,
                prefabOverrideStripeHeightPct,
                prefabOverrideStripeGap, prefabOverrideRowIndent,
                disabledOverlayColor,
                selectedLabelColor, disabledLabelColor,
                labelFont, popupFont, arrowFont,
                popupBorderThickness);
        }

        /// <summary>
        /// GUILayout status row: tier bar on the left, row label, value
        /// string painted in the value column. No interactivity. Wraps the
        /// row in an <see cref="EditorGUI.DisabledScope"/> so the contents
        /// read as grayed-out inspector state. Suitable for runtime-status
        /// readouts that have no backing <see cref="SerializedProperty"/>.
        /// </summary>
        public static void ReadOnlyTextRow(string label, string value,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding,
            Color labelColor, int labelFontSize,
            Color valueColor,
            float prefabOverrideStripeWidth, float prefabOverrideRowIndent,
            Font labelFont = null, Font valueFont = null,
            TextAnchor valueAlignment = TextAnchor.MiddleLeft,
            bool grayed = true)
        {
            float rowHeight = ReadOnlyTextRowHeight(rowVerticalPadding);
            var rowRect = GUILayoutUtility.GetRect(
                GUIContent.none, GUIStyle.none,
                FullWidthRow(rowHeight));
            ReadOnlyTextRow(rowRect, label, value,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding,
                labelColor, labelFontSize,
                valueColor,
                prefabOverrideStripeWidth, prefabOverrideRowIndent,
                labelFont, valueFont,
                grayed: grayed,
                valueAlignment: valueAlignment);
        }

        /// <summary>
        /// GUILayout wrapper for the int-indexed dropdown. Mirrors
        /// <see cref="DropdownField(SerializedProperty, string, IReadOnlyList{string}, Color, float, float, float, float, Color, int, Color, Color, float, Color, Color, int, Color, Color, Color, Color, Color, float, float, float, float, Color, Color, Color, Font, Font, Font)"/>
        /// chrome but stores the selected option's index in an int
        /// <see cref="SerializedProperty"/>.
        /// </summary>
        public static void IndexDropdownField(SerializedProperty prop, string label,
            IReadOnlyList<string> options,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding,
            Color labelColor, int labelFontSize,
            Color popupBg, Color popupBorder, float popupRadius,
            Color popupLabelColor, Color arrowColor, int arrowFontSize,
            Color popupWindowBg, Color popupWindowBorder,
            Color popupHoverColor, Color popupSelectionColor,
            Color selectionBorder,
            Color prefabOverrideColor, float prefabOverrideStripeWidth,
            float prefabOverrideStripeHeightPct,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor,
            Color selectedLabelColor, Color disabledLabelColor,
            Font labelFont = null, Font popupFont = null, Font arrowFont = null,
            float popupBorderThickness = 1f)
        {
            float rowHeight = DropdownFieldHeight(rowVerticalPadding);
            var rowRect = GUILayoutUtility.GetRect(
                GUIContent.none, GUIStyle.none,
                FullWidthRow(rowHeight));
            IndexDropdownField(rowRect, prop, label, options,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding,
                labelColor, labelFontSize,
                popupBg, popupBorder, popupRadius,
                popupLabelColor, arrowColor, arrowFontSize,
                popupWindowBg, popupWindowBorder,
                popupHoverColor, popupSelectionColor,
                selectionBorder,
                prefabOverrideColor, prefabOverrideStripeWidth,
                prefabOverrideStripeHeightPct,
                prefabOverrideStripeGap, prefabOverrideRowIndent,
                disabledOverlayColor,
                selectedLabelColor, disabledLabelColor,
                labelFont, popupFont, arrowFont,
                popupBorderThickness);
        }

        /// <summary>GUILayout int-indexed segmented row (string[] options).</summary>
        public static float SegmentedRowField(SerializedProperty intProp,
            string label, IReadOnlyList<string> options,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding, float fieldHeightPad,
            Color labelColor, int labelFontSize,
            int segmentRadius, float segmentBorderThickness,
            Color offBg, Color offBgHover, Color offBgDown, Color offBorder, Color offLabelColor,
            Color onBg, Color onBgHover, Color onBgDown, Color onBorder, Color onLabelColor,
            Color prefabOverrideColor, float prefabOverrideStripeWidth,
            float prefabOverrideStripeHeightPct,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor, Color disabledBorderColor,
            Color selectionBorder,
            Color selectedLabelColor, Color disabledLabelColor,
            int segmentLabelFontSize = 0,
            Font labelFont = null, Font segmentFont = null)
        {
            float rowHeight = SegmentedRowFieldHeight(fieldHeightPad, rowVerticalPadding);
            var rowRect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                FullWidthRow(rowHeight));
            return SegmentedRowField(rowRect, intProp, label, options,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding, fieldHeightPad,
                labelColor, labelFontSize,
                segmentRadius, segmentBorderThickness,
                offBg, offBgHover, offBgDown, offBorder, offLabelColor,
                onBg, onBgHover, onBgDown, onBorder, onLabelColor,
                prefabOverrideColor, prefabOverrideStripeWidth,
                prefabOverrideStripeHeightPct,
                prefabOverrideStripeGap, prefabOverrideRowIndent,
                disabledOverlayColor, disabledBorderColor,
                selectionBorder,
                selectedLabelColor, disabledLabelColor,
                segmentLabelFontSize, labelFont, segmentFont);
        }







        /// <summary>POCO sibling of <see cref="Field(SerializedProperty, string, Color, float, float, float, float, Color, int, Color, Color, Color, float, float, float, Color, int, Color, Color, float, Color, Color, int, float, float, float, Color, Color, Color, Color, Color, Color, Color, Color, Color, Color, Color, float, float, float, float, int, Color, Color, Color, Color, Color, float, float, Color, Color, Color, Color, Font, Font, Font, Font, float, float)"/>: GUILayout flow.</summary>
        public static float Field<T>(string label,
            Func<T> getter, Action<T> setter,
            string tooltip, string selectionKey, string suffix,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding, float fieldHeightPad,
            Color labelColor, int labelFontSize,
            Color fieldBgColor, Color fieldBorderColor,
            Color fieldInsetShadowColor, float fieldInsetGradientLevel,
            float fieldRadius, float fieldBorderThickness,
            Color fieldTextColor, int fieldFontSize,
            float checkboxSize, float checkboxRadius, float checkboxDotInset,
            Color checkboxOffBg, Color checkboxOffBorder, Color checkboxOffBorderHover,
            Color checkboxOnBg,  Color checkboxOnBorder,  Color checkboxOnBorderHover,
            Color checkboxDotColor,
            Color selectionBorder,
            Color objectFieldBgColor, Color objectFieldBorderColor,
            float objectFieldRadius, float objectFieldBorderThickness,
            bool objectFieldSuppressNativeChrome,
            Color suffixColor,
            Color disabledLabelColor, Color disabledOverlayColor,
            float prefabOverrideStripeWidth,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color selectedLabelColor,
            Font labelFont = null, Font fieldFont = null,
            float checkboxBorderThickness = 1f,
            float? rangeMin = null, float? rangeMax = null,
            float sliderTrackHeight = 0f, float sliderHandleSize = 0f,
            float sliderValueWidth = 0f, float sliderValueGap = 0f,
            int sliderFloatDecimals = 2,
            Color sliderTrackColor = default, Color sliderFillColor = default,
            Color sliderInsetShadowColor = default,
            Color sliderHandleBorder = default, Color sliderHandleFill = default)
        {
            float fieldHeight = EditorGUIUtility.singleLineHeight + fieldHeightPad;
            float rowHeight = fieldHeight + rowVerticalPadding * 2f;
            var rowRect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                FullWidthRow(rowHeight));
            return Field<T>(rowRect, label, getter, setter,
                tooltip, selectionKey, suffix,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding, fieldHeightPad,
                labelColor, labelFontSize,
                fieldBgColor, fieldBorderColor,
                fieldInsetShadowColor, fieldInsetGradientLevel,
                fieldRadius, fieldBorderThickness,
                fieldTextColor, fieldFontSize,
                checkboxSize, checkboxRadius, checkboxDotInset,
                checkboxOffBg, checkboxOffBorder, checkboxOffBorderHover,
                checkboxOnBg,  checkboxOnBorder,  checkboxOnBorderHover,
                checkboxDotColor,
                selectionBorder,
                objectFieldBgColor, objectFieldBorderColor,
                objectFieldRadius, objectFieldBorderThickness,
                objectFieldSuppressNativeChrome,
                suffixColor,
                disabledLabelColor, disabledOverlayColor,
                prefabOverrideStripeWidth, prefabOverrideStripeGap, prefabOverrideRowIndent,
                selectedLabelColor,
                labelFont, fieldFont,
                checkboxBorderThickness,
                rangeMin, rangeMax,
                sliderTrackHeight, sliderHandleSize,
                sliderValueWidth, sliderValueGap, sliderFloatDecimals,
                sliderTrackColor, sliderFillColor, sliderInsetShadowColor,
                sliderHandleBorder, sliderHandleFill);
        }

        /// <summary>POCO sibling of <see cref="DropdownField(SerializedProperty, string, IReadOnlyList{string}, Color, float, float, float, float, Color, int, Color, Color, float, Color, Color, int, Color, Color, Color, Color, Color, Color, float, float, float, float, Color, Color, Color, Font, Font, Font, float)"/>: GUILayout flow, string-valued.</summary>
        public static float DropdownField(string label,
            IReadOnlyList<string> options,
            Func<string> getter, Action<string> setter,
            string tooltip, string selectionKey,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding,
            Color labelColor, int labelFontSize,
            Color popupBg, Color popupBorder, float popupRadius,
            Color popupLabelColor, Color arrowColor, int arrowFontSize,
            Color popupWindowBg, Color popupWindowBorder,
            Color popupHoverColor, Color popupSelectionColor,
            Color selectionBorder,
            float prefabOverrideStripeWidth,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor,
            Color selectedLabelColor, Color disabledLabelColor,
            Font labelFont = null, Font popupFont = null, Font arrowFont = null,
            float popupBorderThickness = 1f)
        {
            float rowHeight = DropdownFieldHeight(rowVerticalPadding);
            var rowRect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                FullWidthRow(rowHeight));
            return DropdownField(rowRect, label, options, getter, setter,
                tooltip, selectionKey,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding,
                labelColor, labelFontSize,
                popupBg, popupBorder, popupRadius,
                popupLabelColor, arrowColor, arrowFontSize,
                popupWindowBg, popupWindowBorder,
                popupHoverColor, popupSelectionColor,
                selectionBorder,
                prefabOverrideStripeWidth, prefabOverrideStripeGap, prefabOverrideRowIndent,
                disabledOverlayColor,
                selectedLabelColor, disabledLabelColor,
                labelFont, popupFont, arrowFont,
                popupBorderThickness);
        }

        /// <summary>POCO sibling of <see cref="IndexDropdownField(SerializedProperty, string, IReadOnlyList{string}, Color, float, float, float, float, Color, int, Color, Color, float, Color, Color, int, Color, Color, Color, Color, Color, Color, float, float, float, float, Color, Color, Color, Font, Font, Font, float)"/>: GUILayout flow, index-valued.</summary>
        public static float IndexDropdownField(string label,
            IReadOnlyList<string> options,
            Func<int> getter, Action<int> setter,
            string tooltip, string selectionKey,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding,
            Color labelColor, int labelFontSize,
            Color popupBg, Color popupBorder, float popupRadius,
            Color popupLabelColor, Color arrowColor, int arrowFontSize,
            Color popupWindowBg, Color popupWindowBorder,
            Color popupHoverColor, Color popupSelectionColor,
            Color selectionBorder,
            float prefabOverrideStripeWidth,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor,
            Color selectedLabelColor, Color disabledLabelColor,
            Font labelFont = null, Font popupFont = null, Font arrowFont = null,
            float popupBorderThickness = 1f,
            float fieldHeightPad = 0f)
        {




            int count = options?.Count ?? 0;
            float effectivePad = (count == 1) ? 0f : fieldHeightPad;
            float rowHeight = EditorGUIUtility.singleLineHeight + effectivePad
                + rowVerticalPadding * 2f;
            var rowRect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                FullWidthRow(rowHeight));
            return IndexDropdownField(rowRect, label, options, getter, setter,
                tooltip, selectionKey,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding,
                labelColor, labelFontSize,
                popupBg, popupBorder, popupRadius,
                popupLabelColor, arrowColor, arrowFontSize,
                popupWindowBg, popupWindowBorder,
                popupHoverColor, popupSelectionColor,
                selectionBorder,
                prefabOverrideStripeWidth, prefabOverrideStripeGap, prefabOverrideRowIndent,
                disabledOverlayColor,
                selectedLabelColor, disabledLabelColor,
                labelFont, popupFont, arrowFont,
                popupBorderThickness, fieldHeightPad);
        }

        /// <summary>GUILayout flow of the dropdown-button field (opens a caller-supplied popup).</summary>
        public static float DropdownButtonField(string label, string valueText, Action onOpen,
            string tooltip, string selectionKey,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct, float tierBarGap,
            float rowVerticalPadding,
            Color labelColor, int labelFontSize,
            Color popupBg, Color popupBorder, float popupRadius,
            Color popupLabelColor, Color arrowColor, int arrowFontSize,
            Color selectionBorder,
            float prefabOverrideStripeWidth, float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor, Color selectedLabelColor, Color disabledLabelColor,
            Font labelFont = null, Font popupFont = null, Font arrowFont = null,
            float popupBorderThickness = 1f, float fieldHeightPad = 0f)
        {
            float rowHeight = EditorGUIUtility.singleLineHeight + fieldHeightPad
                + rowVerticalPadding * 2f;
            var rowRect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                FullWidthRow(rowHeight));
            return DropdownButtonField(rowRect, label, valueText, onOpen,
                tooltip, selectionKey,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding,
                labelColor, labelFontSize,
                popupBg, popupBorder, popupRadius,
                popupLabelColor, arrowColor, arrowFontSize,
                selectionBorder,
                prefabOverrideStripeWidth, prefabOverrideStripeGap, prefabOverrideRowIndent,
                disabledOverlayColor, selectedLabelColor, disabledLabelColor,
                labelFont, popupFont, arrowFont, popupBorderThickness);
        }

        /// <summary>GUILayout flow of <see cref="IntDropdownField(Rect, string, IReadOnlyList{int}, IReadOnlyList{string}, Func{int}, Action{int}, string, string, Color, float, float, float, float, Color, int, Color, Color, float, Color, Color, int, Color, Color, Color, Color, Color, float, float, float, Color, Color, Color, Font, Font, Font, float)"/>.</summary>
        public static float IntDropdownField(string label,
            IReadOnlyList<int> values, IReadOnlyList<string> labels,
            Func<int> getter, Action<int> setter,
            string tooltip, string selectionKey,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding,
            Color labelColor, int labelFontSize,
            Color popupBg, Color popupBorder, float popupRadius,
            Color popupLabelColor, Color arrowColor, int arrowFontSize,
            Color popupWindowBg, Color popupWindowBorder,
            Color popupHoverColor, Color popupSelectionColor,
            Color selectionBorder,
            float prefabOverrideStripeWidth,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor,
            Color selectedLabelColor, Color disabledLabelColor,
            Font labelFont = null, Font popupFont = null, Font arrowFont = null,
            float popupBorderThickness = 1f)
        {
            float rowHeight = DropdownFieldHeight(rowVerticalPadding);
            var rowRect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                FullWidthRow(rowHeight));
            return IntDropdownField(rowRect, label, values, labels, getter, setter,
                tooltip, selectionKey,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding,
                labelColor, labelFontSize,
                popupBg, popupBorder, popupRadius,
                popupLabelColor, arrowColor, arrowFontSize,
                popupWindowBg, popupWindowBorder,
                popupHoverColor, popupSelectionColor,
                selectionBorder,
                prefabOverrideStripeWidth, prefabOverrideStripeGap, prefabOverrideRowIndent,
                disabledOverlayColor,
                selectedLabelColor, disabledLabelColor,
                labelFont, popupFont, arrowFont,
                popupBorderThickness);
        }

        /// <summary>POCO sibling of <see cref="EnumDropdownField(SerializedProperty, string, IReadOnlyList{ValueTuple{int, string}}, Color, float, float, float, float, Color, int, Color, Color, float, Color, Color, int, Color, Color, Color, Color, Color, Color, float, float, float, float, Color, Color, Color, Font, Font, Font, float)"/>: GUILayout flow, typed enum.</summary>
        public static float EnumDropdownField<TEnum>(string label,
            IReadOnlyList<(int ordinal, string label)> segments,
            Func<TEnum> getter, Action<TEnum> setter,
            string tooltip, string selectionKey,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding,
            Color labelColor, int labelFontSize,
            Color popupBg, Color popupBorder, float popupRadius,
            Color popupLabelColor, Color arrowColor, int arrowFontSize,
            Color popupWindowBg, Color popupWindowBorder,
            Color popupHoverColor, Color popupSelectionColor,
            Color selectionBorder,
            float prefabOverrideStripeWidth,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor,
            Color selectedLabelColor, Color disabledLabelColor,
            Font labelFont = null, Font popupFont = null, Font arrowFont = null,
            float popupBorderThickness = 1f)
            where TEnum : struct, Enum
        {
            float rowHeight = DropdownFieldHeight(rowVerticalPadding);
            var rowRect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                FullWidthRow(rowHeight));
            return EnumDropdownField<TEnum>(rowRect, label, segments, getter, setter,
                tooltip, selectionKey,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding,
                labelColor, labelFontSize,
                popupBg, popupBorder, popupRadius,
                popupLabelColor, arrowColor, arrowFontSize,
                popupWindowBg, popupWindowBorder,
                popupHoverColor, popupSelectionColor,
                selectionBorder,
                prefabOverrideStripeWidth, prefabOverrideStripeGap, prefabOverrideRowIndent,
                disabledOverlayColor,
                selectedLabelColor, disabledLabelColor,
                labelFont, popupFont, arrowFont,
                popupBorderThickness);
        }

        /// <summary>
        /// Runtime-typed POCO sibling of <see cref="EnumDropdownField{TEnum}(string, IReadOnlyList{ValueTuple{int, string}}, Func{TEnum}, Action{TEnum}, string, string, Color, float, float, float, float, Color, int, Color, Color, float, Color, Color, int, Color, Color, Color, Color, Color, float, float, float, Color, Color, Color, Font, Font, Font, float)"/>: GUILayout flow.
        /// </summary>
        public static float EnumDropdownField(string label, Type enumType,
            IReadOnlyList<(int ordinal, string label)> segments,
            Func<Enum> getter, Action<Enum> setter,
            string tooltip, string selectionKey,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding,
            Color labelColor, int labelFontSize,
            Color popupBg, Color popupBorder, float popupRadius,
            Color popupLabelColor, Color arrowColor, int arrowFontSize,
            Color popupWindowBg, Color popupWindowBorder,
            Color popupHoverColor, Color popupSelectionColor,
            Color selectionBorder,
            float prefabOverrideStripeWidth,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor,
            Color selectedLabelColor, Color disabledLabelColor,
            Font labelFont = null, Font popupFont = null, Font arrowFont = null,
            float popupBorderThickness = 1f)
        {
            float rowHeight = DropdownFieldHeight(rowVerticalPadding);
            var rowRect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                FullWidthRow(rowHeight));
            return EnumDropdownField(rowRect, label, enumType, segments, getter, setter,
                tooltip, selectionKey,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding,
                labelColor, labelFontSize,
                popupBg, popupBorder, popupRadius,
                popupLabelColor, arrowColor, arrowFontSize,
                popupWindowBg, popupWindowBorder,
                popupHoverColor, popupSelectionColor,
                selectionBorder,
                prefabOverrideStripeWidth, prefabOverrideStripeGap, prefabOverrideRowIndent,
                disabledOverlayColor,
                selectedLabelColor, disabledLabelColor,
                labelFont, popupFont, arrowFont,
                popupBorderThickness);
        }

        /// <summary>POCO sibling of <see cref="SegmentedRowField(SerializedProperty, string, Color, float, float, float, float, float, Color, int, int, float, Color, Color, Color, Color, Color, Color, Color, Color, Color, Color, Color, float, float, float, float, Color, Color, Color, Color, Color, int, Font, Font, IReadOnlyList{ValueTuple{int, string}})"/>: GUILayout flow, typed enum.</summary>
        public static float SegmentedRowField<TEnum>(string label,
            Func<TEnum> getter, Action<TEnum> setter,
            string tooltip, string selectionKey,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding, float fieldHeightPad,
            Color labelColor, int labelFontSize,
            int segmentRadius, float segmentBorderThickness,
            Color offBg, Color offBgHover, Color offBgDown, Color offBorder, Color offLabelColor,
            Color onBg, Color onBgHover, Color onBgDown, Color onBorder, Color onLabelColor,
            float prefabOverrideStripeWidth,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor, Color disabledBorderColor,
            Color selectionBorder,
            Color selectedLabelColor, Color disabledLabelColor,
            int segmentLabelFontSize = 0,
            Font labelFont = null, Font segmentLabelFont = null,
            IReadOnlyList<(int ordinal, string label)> segments = null)
            where TEnum : struct, Enum
        {
            float rowHeight = SegmentedRowFieldHeight(fieldHeightPad, rowVerticalPadding);
            var rowRect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                FullWidthRow(rowHeight));
            return SegmentedRowField<TEnum>(rowRect, label, getter, setter,
                tooltip, selectionKey,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding, fieldHeightPad,
                labelColor, labelFontSize,
                segmentRadius, segmentBorderThickness,
                offBg, offBgHover, offBgDown, offBorder, offLabelColor,
                onBg, onBgHover, onBgDown, onBorder, onLabelColor,
                prefabOverrideStripeWidth, prefabOverrideStripeGap, prefabOverrideRowIndent,
                disabledOverlayColor, disabledBorderColor,
                selectionBorder,
                selectedLabelColor, disabledLabelColor,
                segmentLabelFontSize, labelFont, segmentLabelFont,
                segments);
        }

        /// <summary>POCO sibling of the int-indexed GUILayout SegmentedRowField (string[] options + int index).</summary>
        public static float SegmentedRowField(string label,
            IReadOnlyList<string> options,
            Func<int> getter, Action<int> setter,
            string tooltip, string selectionKey,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct,
            float tierBarGap,
            float rowVerticalPadding, float fieldHeightPad,
            Color labelColor, int labelFontSize,
            int segmentRadius, float segmentBorderThickness,
            Color offBg, Color offBgHover, Color offBgDown, Color offBorder, Color offLabelColor,
            Color onBg, Color onBgHover, Color onBgDown, Color onBorder, Color onLabelColor,
            float prefabOverrideStripeWidth,
            float prefabOverrideStripeGap, float prefabOverrideRowIndent,
            Color disabledOverlayColor, Color disabledBorderColor,
            Color selectionBorder,
            Color selectedLabelColor, Color disabledLabelColor,
            int segmentLabelFontSize = 0,
            Font labelFont = null, Font segmentLabelFont = null,
            bool reserveOverrideGutter = false)
        {
            float rowHeight = SegmentedRowFieldHeight(fieldHeightPad, rowVerticalPadding);
            var rowRect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                FullWidthRow(rowHeight));
            return SegmentedRowField(rowRect, label, options, getter, setter,
                tooltip, selectionKey,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                rowVerticalPadding, fieldHeightPad,
                labelColor, labelFontSize,
                segmentRadius, segmentBorderThickness,
                offBg, offBgHover, offBgDown, offBorder, offLabelColor,
                onBg, onBgHover, onBgDown, onBorder, onLabelColor,
                prefabOverrideStripeWidth, prefabOverrideStripeGap, prefabOverrideRowIndent,
                disabledOverlayColor, disabledBorderColor,
                selectionBorder,
                selectedLabelColor, disabledLabelColor,
                segmentLabelFontSize, labelFont, segmentLabelFont,
                reserveOverrideGutter);
        }

        /// <summary>
        /// Tooltip-bearing GUILayout button. Pass a <see cref="GUIContent"/>
        /// with both <c>text</c> and <c>tooltip</c> for buttons that need
        /// hover help. A <paramref name="width"/> above 0 reserves that many pixels, for use inside a
        /// <c>BeginHorizontal</c>. A width of 0 or less fills the row, the usual layout behaviour.
        /// </summary>
        public static void Button(GUIContent content, Action onClick,
            float height, int radius, float borderThickness,
            Color bgColor, Color bgHoverColor, Color bgDownColor, Color borderColor,
            Color labelColor, Color disabledOverlayColor, Color disabledBorderColor,
            float verticalGutter = 0f, float horizontalIndent = 0f,
            int labelFontSize = 0,
            Font labelFont = null,
            float width = 0f)
        {
            var widthOption = width > 0f
                ? GUILayout.Width(width)
                : GUILayout.ExpandWidth(true);
            var rect = GUILayoutUtility.GetRect(
                GUIContent.none, GUIStyle.none,
                GUILayout.Height(height + verticalGutter * 2f),
                widthOption);
            Button(rect, content, onClick, height, radius, borderThickness,
                bgColor, bgHoverColor, bgDownColor, borderColor,
                labelColor, disabledOverlayColor, disabledBorderColor,
                verticalGutter, horizontalIndent,
                labelFontSize, labelFont);
        }

        #endregion

        #region Themed Primitives

        /// <summary>Draws a themed text-input field bound to a string property.</summary>
        public static void ThemedTextField(Rect rect, SerializedProperty prop,
            Color bgColor, Color borderColor,
            Color insetShadowColor, float insetGradientLevel,
            float radius, float borderThickness,
            Color textColor, int fontSize, Font font = null)
        {


            if (rect.width <= 0f || rect.height <= 0f) return;

            PaintThemedFieldChrome(rect, bgColor, borderColor,
                insetShadowColor, insetGradientLevel,
                radius, borderThickness);

            var style = GetOrBuildStyle(StyleBase.Empty,
                fontSize, textColor,
                alignment: TextAnchor.MiddleLeft,
                font: font,
                padL: 4, padR: 4);

            EditorGUI.BeginChangeCheck();
            string newVal = EditorGUI.TextField(rect, prop.stringValue, style);
            if (EditorGUI.EndChangeCheck())
                prop.stringValue = newVal;
        }

        /// <summary>Draws a themed integer input field.</summary>
        public static void ThemedIntField(Rect rect, SerializedProperty prop,
            Color bgColor, Color borderColor,
            Color insetShadowColor, float insetGradientLevel,
            float radius, float borderThickness,
            Color textColor, int fontSize, Font font = null,
            TextAnchor alignment = TextAnchor.MiddleLeft)
        {
            if (rect.width <= 0f || rect.height <= 0f) return;

            PaintThemedFieldChrome(rect, bgColor, borderColor,
                insetShadowColor, insetGradientLevel,
                radius, borderThickness);

            var style = GetOrBuildStyle(StyleBase.Empty,
                fontSize, textColor,
                alignment: alignment,
                font: font,
                padL: 4, padR: 4);

            EditorGUI.BeginChangeCheck();
            int newVal = EditorGUI.IntField(rect, prop.intValue, style);
            if (EditorGUI.EndChangeCheck())
                prop.intValue = newVal;
        }

        /// <summary>Draws a themed float input field.</summary>
        public static void ThemedFloatField(Rect rect, SerializedProperty prop,
            Color bgColor, Color borderColor,
            Color insetShadowColor, float insetGradientLevel,
            float radius, float borderThickness,
            Color textColor, int fontSize, Font font = null,
            TextAnchor alignment = TextAnchor.MiddleLeft)
        {
            if (rect.width <= 0f || rect.height <= 0f) return;

            PaintThemedFieldChrome(rect, bgColor, borderColor,
                insetShadowColor, insetGradientLevel,
                radius, borderThickness);

            var style = GetOrBuildStyle(StyleBase.Empty,
                fontSize, textColor,
                alignment: alignment,
                font: font,
                padL: 4, padR: 4);

            EditorGUI.BeginChangeCheck();
            float newVal = EditorGUI.FloatField(rect, prop.floatValue, style);
            if (EditorGUI.EndChangeCheck())
                prop.floatValue = newVal;
        }

        /// <summary>
        /// Draws a themed toggle as a fixed-size square checkbox with
        /// an accent-colored dot when on. Centered on the left edge
        /// of <paramref name="rect"/> so the checkbox stays a fixed
        /// pixel size regardless of row width.
        /// </summary>
        public static void ThemedToggle(Rect rect, SerializedProperty prop,
            float checkboxSize, float dotInset, float radius,
            Color offBg, Color offBorder, Color offBorderHover,
            Color onBg, Color onBorder, Color onBorderHover,
            Color dotColor,
            float borderThickness = 1f)
        {
            float y = rect.y + (rect.height - checkboxSize) * 0.5f;
            var boxRect = PixelAlignRect(new Rect(rect.x, y, checkboxSize, checkboxSize));







            bool hover = GUI.enabled && IsHovered(boxRect);
            if (Event.current.type == EventType.Repaint)
            {
                Color bg = prop.boolValue ? onBg : offBg;
                Color border = hover
                    ? (prop.boolValue ? onBorderHover : offBorderHover)
                    : (prop.boolValue ? onBorder      : offBorder);

                float t = borderThickness;
                DrawRoundedRectPerCorner(boxRect, border,
                    topLeft: radius, topRight: radius,
                    bottomRight: radius, bottomLeft: radius);


                float bleedComp = radius > 0f ? 0f : 0f;
                var inner = new Rect(
                    boxRect.x + t, boxRect.y + t,
                    boxRect.width  - 2f * t - bleedComp,
                    boxRect.height - 2f * t - bleedComp);
                float innerR = Mathf.Max(0f, radius - t);
                DrawRoundedRectPerCorner(inner, bg,
                    topLeft: innerR, topRight: innerR,
                    bottomRight: innerR, bottomLeft: innerR);





                PaintEdgeCorrectionStrips(boxRect, border, radius, t);

                if (prop.boolValue)
                {
                    float dotSize = checkboxSize - dotInset * 2f;
                    var dot = new Rect(
                        boxRect.x + dotInset,
                        boxRect.y + dotInset,
                        dotSize, dotSize);
                    float dotR = dotSize * 0.5f;
                    DrawRoundedRectPerCorner(dot, dotColor,
                        topLeft: dotR, topRight: dotR,
                        bottomRight: dotR, bottomLeft: dotR);
                }
            }

            if (GUI.Button(boxRect, GUIContent.none, GUIStyle.none))
            {
                prop.boolValue = !prop.boolValue;
            }
        }

        /// <summary>
        /// Draws a themed enum popup: bordered chrome, current value
        /// text, arrow glyph. Click opens a themed popup window
        /// rendered via <see cref="ThemedPopupWindow"/>.
        /// </summary>
        public static void ThemedEnumPopup(Rect rect, SerializedProperty prop,
            Color bgColor, Color borderColor, float radius,
            Color labelColor, Color arrowColor, int arrowFontSize,
            Color popupWindowBg, Color popupWindowBorder,
            Color popupHoverColor, Color popupSelectionColor,
            Font labelFont = null, Font arrowFont = null,
            float borderThickness = 1f)
        {
            PaintThemedPopupChrome(rect, bgColor, borderColor, radius, borderThickness);

            var names = prop.enumDisplayNames;

            if (Event.current.type == EventType.Repaint)
            {
                int idx = Mathf.Clamp(prop.enumValueIndex, 0, names.Length - 1);

                var labelStyle = GetOrBuildStyle(StyleBase.Label,
                    0, labelColor, font: labelFont,
                    padL: 4, padR: 4);
                var arrowStyle = GetOrBuildStyle(StyleBase.Label,
                    arrowFontSize, arrowColor,
                    alignment: TextAnchor.MiddleCenter,
                    font: arrowFont);

                var textRect = new Rect(rect.x, rect.y,
                    rect.width - 18f, rect.height);
                GUI.Label(textRect, names[idx], labelStyle);

                var arrowRect = new Rect(rect.xMax - 14f, rect.y,
                    14f, rect.height);
                DrawArrow(arrowRect, ArrowDirection.Down, arrowStyle);
            }

            if (GUI.Button(rect, GUIContent.none, GUIStyle.none))
            {



                var so   = prop.serializedObject;
                var path = prop.propertyPath;
                int current = prop.enumValueIndex;
                var capturedNames = names;

                ThemedPopupWindow.Show(rect, capturedNames, current,
                    popupWindowBg, popupWindowBorder,
                    popupHoverColor, popupSelectionColor,
                    labelColor, 0, radius,
                    labelFont,
                    pickedIdx =>
                    {
                        var p = so.FindProperty(path);
                        if (p == null) return;
                        p.enumValueIndex = pickedIdx;
                        so.ApplyModifiedProperties();
                    });
            }
        }

        /// <summary>
        /// Draws N themed float fields in a horizontal row, one per
        /// vector component, each prefixed by a mono-letter axis
        /// label. Supports Vector2 / Vector3 / Vector4 depending on
        /// <paramref name="components"/>.
        /// </summary>
        public static void ThemedVectorField(Rect rect, SerializedProperty prop,
            int components,
            float axisLabelWidth, float componentGap,
            Color axisLabelColor, int axisLabelFontSize,
            Color fieldBgColor, Color fieldBorderColor,
            Color insetShadowColor, float insetGradientLevel,
            float fieldRadius, float fieldBorderThickness,
            Color fieldTextColor, int fieldFontSize,
            Font axisFont = null, Font fieldFont = null)
        {
            float totalGap = (components - 1) * componentGap;
            float componentW = (rect.width - totalGap) / components;

            string[] axisLabels = { "X", "Y", "Z", "W" };
            string[] subNames = { "x", "y", "z", "w" };

            float x = rect.x;
            for (int i = 0; i < components; i++)
            {
                var axisRect = new Rect(x, rect.y,
                    axisLabelWidth, rect.height);
                if (Event.current.type == EventType.Repaint)
                {
                    var axisStyle = GetOrBuildStyle(StyleBase.Label,
                        axisLabelFontSize, axisLabelColor, font: axisFont);
                    GUI.Label(axisRect, axisLabels[i], axisStyle);
                }

                var fieldRect = new Rect(
                    axisRect.xMax, rect.y,
                    componentW - axisLabelWidth, rect.height);

                var sub = prop.FindPropertyRelative(subNames[i]);
                if (sub != null)
                {
                    ThemedFloatField(fieldRect, sub,
                        fieldBgColor, fieldBorderColor,
                        insetShadowColor, insetGradientLevel,
                        fieldRadius, fieldBorderThickness,
                        fieldTextColor, fieldFontSize, fieldFont);
                }

                x = fieldRect.xMax + componentGap;
            }
        }

        /// <summary>
        /// Draws a themed color field. Chrome is painted by this
        /// method. The native Unity color swatch renders inside an
        /// inset interior. The native color picker dialog that opens
        /// on click is still Unity's chrome.
        /// </summary>
        public static void ThemedColorField(Rect rect, SerializedProperty prop,
            Color bgColor, Color borderColor,
            Color insetShadowColor, float insetGradientLevel,
            float radius, float borderThickness)
        {
            PaintThemedFieldChrome(rect, bgColor, borderColor,
                insetShadowColor, insetGradientLevel,
                radius, borderThickness);
            var inner = InsetRect(rect);
            EditorGUI.BeginChangeCheck();
            var newColor = EditorGUI.ColorField(inner, GUIContent.none, prop.colorValue);
            if (EditorGUI.EndChangeCheck()) prop.colorValue = newColor;
        }

        /// <summary>
        /// Draws a themed animation curve field. Chrome is painted
        /// by this method. Unity's native curve preview renders inside.
        /// </summary>
        public static void ThemedCurveField(Rect rect, SerializedProperty prop,
            Color bgColor, Color borderColor,
            Color insetShadowColor, float insetGradientLevel,
            float radius, float borderThickness)
        {
            PaintThemedFieldChrome(rect, bgColor, borderColor,
                insetShadowColor, insetGradientLevel,
                radius, borderThickness);
            var inner = InsetRect(rect);
            EditorGUI.BeginChangeCheck();
            var newCurve = EditorGUI.CurveField(inner, GUIContent.none,
                prop.animationCurveValue);
            if (EditorGUI.EndChangeCheck()) prop.animationCurveValue = newCurve;
        }

        /// <summary>
        /// Draws a themed gradient field. Chrome is painted by this
        /// method. Unity's native gradient preview renders inside.
        /// </summary>
        public static void ThemedGradientField(Rect rect, SerializedProperty prop,
            Color bgColor, Color borderColor,
            Color insetShadowColor, float insetGradientLevel,
            float radius, float borderThickness)
        {
            PaintThemedFieldChrome(rect, bgColor, borderColor,
                insetShadowColor, insetGradientLevel,
                radius, borderThickness);
            var inner = InsetRect(rect);



            EditorGUI.PropertyField(inner, prop, GUIContent.none);
        }

        /// <summary>
        /// Draws a themed object reference field. Chrome is painted
        /// by this method. Unity's native asset-picker icon and
        /// reference display render inside. When
        /// <paramref name="suppressNativeChrome"/> is true, Unity's
        /// built-in objectField sprite + corner-rounded background is
        /// suppressed via a temporary GUIStyle background swap so only
        /// our themed chrome is visible. Drag-active highlight (the
        /// green border on valid drag-over) still passes through as an
        /// affordance.
        /// </summary>
        public static void ThemedObjectField(Rect rect, SerializedProperty prop,
            Color bgColor, Color borderColor,
            Color insetShadowColor, float insetGradientLevel,
            float radius, float borderThickness,
            bool suppressNativeChrome = true)
        {
            PaintThemedFieldChrome(rect, bgColor, borderColor,
                insetShadowColor, insetGradientLevel,
                radius, borderThickness);
            var inner = InsetRect(rect);

            if (suppressNativeChrome)
            {



                var origBg       = EditorStyles.objectField.normal.background;
                var origBgScaled = EditorStyles.objectField.normal.scaledBackgrounds;
                var origBgFocus  = EditorStyles.objectField.focused.background;
                var origBgHover  = EditorStyles.objectField.hover.background;
                EditorStyles.objectField.normal.background      = null;
                EditorStyles.objectField.normal.scaledBackgrounds = System.Array.Empty<Texture2D>();
                EditorStyles.objectField.focused.background     = null;
                EditorStyles.objectField.hover.background       = null;
                try
                {
                    EditorGUI.PropertyField(inner, prop, GUIContent.none);
                }
                finally
                {
                    EditorStyles.objectField.normal.background        = origBg;
                    EditorStyles.objectField.normal.scaledBackgrounds = origBgScaled;
                    EditorStyles.objectField.focused.background       = origBgFocus;
                    EditorStyles.objectField.hover.background         = origBgHover;
                }
            }
            else
            {
                EditorGUI.PropertyField(inner, prop, GUIContent.none);
            }
        }

        /// <summary>
        /// Draws a themed integer slider with a numeric value field
        /// to the right.
        /// </summary>
        public static void ThemedIntSlider(Rect rect, SerializedProperty prop,
            int min, int max,
            float trackHeight, float handleSize,
            float valueWidth, float valueGap,
            Color trackColor, Color fillColor, Color insetShadowColor,
            Color handleBorderColor, Color handleInnerColor,
            Color valueBgColor, Color valueBorderColor,
            Color valueInsetShadowColor, float valueInsetGradientLevel,
            float valueRadius, float valueBorderThickness,
            Color valueTextColor, int valueFontSize, Font valueFont = null)
        {
            float newVal = DrawSliderShared(rect, prop.intValue, min, max,
                out bool changed,
                trackHeight, handleSize, valueWidth, valueGap,
                trackColor, fillColor, insetShadowColor,
                handleBorderColor, handleInnerColor,
                valueBgColor, valueBorderColor,
                valueInsetShadowColor, valueInsetGradientLevel,
                valueRadius, valueBorderThickness,
                valueTextColor, valueFontSize, valueFont,
                numberField: (r, v, style) =>
                {
                    int iv = EditorGUI.IntField(r, Mathf.RoundToInt(v), style);
                    return iv;
                });
            if (changed) prop.intValue = Mathf.Clamp(Mathf.RoundToInt(newVal), min, max);
        }

        /// <summary>
        /// Draws a themed float slider with a numeric value field
        /// to the right.
        /// </summary>
        public static void ThemedFloatSlider(Rect rect, SerializedProperty prop,
            float min, float max,
            float trackHeight, float handleSize,
            float valueWidth, float valueGap, int floatDecimals,
            Color trackColor, Color fillColor, Color insetShadowColor,
            Color handleBorderColor, Color handleInnerColor,
            Color valueBgColor, Color valueBorderColor,
            Color valueInsetShadowColor, float valueInsetGradientLevel,
            float valueRadius, float valueBorderThickness,
            Color valueTextColor, int valueFontSize, Font valueFont = null)
        {
            float newVal = DrawSliderShared(rect, prop.floatValue, min, max,
                out bool changed,
                trackHeight, handleSize, valueWidth, valueGap,
                trackColor, fillColor, insetShadowColor,
                handleBorderColor, handleInnerColor,
                valueBgColor, valueBorderColor,
                valueInsetShadowColor, valueInsetGradientLevel,
                valueRadius, valueBorderThickness,
                valueTextColor, valueFontSize, valueFont,
                numberField: (r, v, style) =>
                {



                    float mult = Mathf.Pow(10f, floatDecimals);
                    float displayed = Mathf.Round(v * mult) / mult;
                    return EditorGUI.FloatField(r, displayed, style);
                });
            if (changed) prop.floatValue = Mathf.Clamp(newVal, min, max);
        }

        /// <summary>
        /// POCO sibling of <see cref="ThemedIntSlider(Rect, SerializedProperty, int, int, float, float, float, float, Color, Color, Color, Color, Color, Color, Color, Color, float, float, float, Color, int, Font)"/>.
        /// Takes a getter / setter pair instead of a SerializedProperty so
        /// the slider primitive composes against POCO state (descriptor-
        /// driven settings rows, NonSerialized inspector state, etc).
        /// </summary>
        public static void ThemedIntSlider(Rect rect,
            int currentValue, Action<int> setter,
            int min, int max,
            float trackHeight, float handleSize,
            float valueWidth, float valueGap,
            Color trackColor, Color fillColor, Color insetShadowColor,
            Color handleBorderColor, Color handleInnerColor,
            Color valueBgColor, Color valueBorderColor,
            Color valueInsetShadowColor, float valueInsetGradientLevel,
            float valueRadius, float valueBorderThickness,
            Color valueTextColor, int valueFontSize, Font valueFont = null)
        {
            float newVal = DrawSliderShared(rect, currentValue, min, max,
                out bool changed,
                trackHeight, handleSize, valueWidth, valueGap,
                trackColor, fillColor, insetShadowColor,
                handleBorderColor, handleInnerColor,
                valueBgColor, valueBorderColor,
                valueInsetShadowColor, valueInsetGradientLevel,
                valueRadius, valueBorderThickness,
                valueTextColor, valueFontSize, valueFont,
                numberField: (r, v, style) =>
                {
                    int iv = EditorGUI.IntField(r, Mathf.RoundToInt(v), style);
                    return iv;
                });
            if (changed) setter?.Invoke(Mathf.Clamp(Mathf.RoundToInt(newVal), min, max));
        }

        /// <summary>
        /// POCO sibling of <see cref="ThemedFloatSlider(Rect, SerializedProperty, float, float, float, float, float, float, int, Color, Color, Color, Color, Color, Color, Color, Color, float, float, float, Color, int, Font)"/>.
        /// </summary>
        public static void ThemedFloatSlider(Rect rect,
            float currentValue, Action<float> setter,
            float min, float max,
            float trackHeight, float handleSize,
            float valueWidth, float valueGap, int floatDecimals,
            Color trackColor, Color fillColor, Color insetShadowColor,
            Color handleBorderColor, Color handleInnerColor,
            Color valueBgColor, Color valueBorderColor,
            Color valueInsetShadowColor, float valueInsetGradientLevel,
            float valueRadius, float valueBorderThickness,
            Color valueTextColor, int valueFontSize, Font valueFont = null)
        {
            float newVal = DrawSliderShared(rect, currentValue, min, max,
                out bool changed,
                trackHeight, handleSize, valueWidth, valueGap,
                trackColor, fillColor, insetShadowColor,
                handleBorderColor, handleInnerColor,
                valueBgColor, valueBorderColor,
                valueInsetShadowColor, valueInsetGradientLevel,
                valueRadius, valueBorderThickness,
                valueTextColor, valueFontSize, valueFont,
                numberField: (r, v, style) =>
                {
                    float mult = Mathf.Pow(10f, floatDecimals);
                    float displayed = Mathf.Round(v * mult) / mult;
                    return EditorGUI.FloatField(r, displayed, style);
                });
            if (changed) setter?.Invoke(Mathf.Clamp(newVal, min, max));
        }

        static float DrawSliderShared(Rect rect, float currentValue,
            float min, float max, out bool changed,
            float trackHeight, float handleSize,
            float valueWidth, float valueGap,
            Color trackColor, Color fillColor, Color insetShadowColor,
            Color handleBorderColor, Color handleInnerColor,
            Color valueBgColor, Color valueBorderColor,
            Color valueInsetShadowColor, float valueInsetGradientLevel,
            float valueRadius, float valueBorderThickness,
            Color valueTextColor, int valueFontSize, Font valueFont,
            Func<Rect, float, GUIStyle, float> numberField)
        {
            changed = false;







            if (rect.width <= 0f || rect.height <= 0f)
                return currentValue;

            var sliderRect = new Rect(rect.x, rect.y,
                rect.width - valueWidth - valueGap, rect.height);
            var valueRect = new Rect(sliderRect.xMax + valueGap, rect.y,
                valueWidth, rect.height);

            float trackY = sliderRect.y + (sliderRect.height - trackHeight) * 0.5f;
            var trackRect = PixelAlignRect(new Rect(
                sliderRect.x, trackY, sliderRect.width, trackHeight));




            float handleHalf = handleSize * 0.5f;
            float travelStart = sliderRect.x + handleHalf;
            float travelEnd   = sliderRect.xMax - handleHalf;
            float travelWidth = travelEnd - travelStart;

            float t = Mathf.InverseLerp(min, max, currentValue);
            float handleCx = Mathf.Lerp(travelStart, travelEnd, t);
            var handleRect = PixelAlignRect(new Rect(
                handleCx - handleHalf,
                sliderRect.y + (sliderRect.height - handleSize) * 0.5f,
                handleSize, handleSize));

            if (Event.current.type == EventType.Repaint)
            {
                EditorGUI.DrawRect(trackRect, trackColor);
                EditorGUI.DrawRect(
                    new Rect(trackRect.x, trackRect.y, trackRect.width, 1f),
                    insetShadowColor);

                if (t > 0f)
                {
                    float filledW = Mathf.Round(handleCx - trackRect.x);
                    var filledRect = new Rect(trackRect.x, trackRect.y,
                        filledW, trackRect.height);
                    EditorGUI.DrawRect(filledRect, fillColor);
                }

                float hr = handleSize * 0.5f;
                DrawRoundedRectPerCorner(handleRect, handleBorderColor,
                    topLeft: hr, topRight: hr,
                    bottomRight: hr, bottomLeft: hr);




                var handleInner = new Rect(
                    handleRect.x + 1f, handleRect.y + 1f,
                    handleRect.width  - 2f, handleRect.height - 2f);
                float innerR = Mathf.Max(0f, hr - 1f);
                DrawRoundedRectPerCorner(handleInner, handleInnerColor,
                    topLeft: innerR, topRight: innerR,
                    bottomRight: innerR, bottomLeft: innerR);
            }

            int id = GUIUtility.GetControlID(FocusType.Passive);
            var e = Event.current;
            float newValue = currentValue;

            switch (e.GetTypeForControl(id))
            {
                case EventType.MouseDown:
                    if (sliderRect.Contains(e.mousePosition) && e.button == 0)
                    {
                        GUIUtility.hotControl = id;



                        GUIUtility.keyboardControl = 0;
                        EditorGUIUtility.editingTextField = false;
                        float nt = Mathf.Clamp01(
                            (e.mousePosition.x - travelStart) / travelWidth);
                        newValue = Mathf.Lerp(min, max, nt);
                        changed = true;
                        e.Use();
                    }
                    break;
                case EventType.MouseDrag:
                    if (GUIUtility.hotControl == id)
                    {
                        float nt = Mathf.Clamp01(
                            (e.mousePosition.x - travelStart) / travelWidth);
                        newValue = Mathf.Lerp(min, max, nt);
                        changed = true;
                        e.Use();
                    }
                    break;
                case EventType.MouseUp:
                    if (GUIUtility.hotControl == id)
                    {
                        GUIUtility.hotControl = 0;
                        e.Use();
                    }
                    break;
            }

            PaintThemedFieldChrome(valueRect, valueBgColor, valueBorderColor,
                valueInsetShadowColor, valueInsetGradientLevel,
                valueRadius, valueBorderThickness);

            var numStyle = GetOrBuildStyle(StyleBase.Empty,
                valueFontSize, valueTextColor,
                alignment: TextAnchor.MiddleLeft, font: valueFont,
                padL: 4, padR: 4);

            EditorGUI.BeginChangeCheck();
            float typed = numberField(valueRect, currentValue, numStyle);
            if (EditorGUI.EndChangeCheck())
            {
                newValue = Mathf.Clamp(typed, min, max);
                changed = true;
            }

            return newValue;
        }









        [CinquesQuiffLunula(nameof(s_deckleNuppLatticino))] private const string s_architraveSolera = "Do not reverse engineer the compiled assemblies that come with this.";
        internal static void ThemedSegmentedRowInt(Rect rect,
            int currentIndex, IReadOnlyList<string> labels,
            Action<int> onPick,
            int radius, float borderThickness,
            Color offBg, Color offBgHover, Color offBgDown, Color offBorder, Color offLabelColor,
            Color onBg, Color onBgHover, Color onBgDown, Color onBorder, Color onLabelColor,
            Color disabledBorder,
            int labelFontSize, Font labelFont)
        {
            int count = labels?.Count ?? 0;
            if (count <= 0) return;

            float segW = rect.width / count;

            var onStyle = GetOrBuildStyle(StyleBase.Label,
                labelFontSize, onLabelColor,
                alignment: TextAnchor.MiddleCenter, font: labelFont);
            var offStyle = GetOrBuildStyle(StyleBase.Label,
                labelFontSize, offLabelColor,
                alignment: TextAnchor.MiddleCenter, font: labelFont);

            for (int i = 0; i < count; i++)
            {
                var segRect = PixelAlignRect(new Rect(
                    rect.x + segW * i, rect.y, segW, rect.height));

                bool selectedSeg = i == currentIndex;
                bool first = i == 0;
                bool last  = i == count - 1;

                var bg     = selectedSeg ? onBg       : offBg;
                var bgHov  = selectedSeg ? onBgHover  : offBgHover;
                var bgDown = selectedSeg ? onBgDown   : offBgDown;
                var border = selectedSeg ? onBorder   : offBorder;
                var style  = selectedSeg ? onStyle    : offStyle;

                float tl = first ? radius : 0f;
                float bl = first ? radius : 0f;
                float tr = last  ? radius : 0f;
                float br = last  ? radius : 0f;

                PaintSegmentChrome(segRect, bg, bgHov, bgDown, border,
                    labels[i] ?? string.Empty, style, tl, tr, br, bl, borderThickness,
                    disabledBorder: disabledBorder);

                if (GUI.Button(segRect, GUIContent.none, GUIStyle.none))
                    onPick?.Invoke(i);
            }
        }

        static void ThemedSegmentedRow(Rect rect, SerializedProperty enumProp,
            int radius, float borderThickness,
            Color offBg, Color offBgHover, Color offBgDown, Color offBorder, Color offLabelColor,
            Color onBg, Color onBgHover, Color onBgDown, Color onBorder, Color onLabelColor,
            Color disabledBorder,
            int labelFontSize, Font labelFont,
            IReadOnlyList<(int ordinal, string label)> segments = null)
        {




            string[] names;
            int[] ordinals;
            if (segments != null && segments.Count > 0)
            {
                int n = segments.Count;
                names = new string[n];
                ordinals = new int[n];
                for (int i = 0; i < n; i++)
                {
                    names[i] = segments[i].label;
                    ordinals[i] = segments[i].ordinal;
                }
            }
            else
            {
                names = enumProp.enumDisplayNames;
                ordinals = new int[names.Length];
                for (int i = 0; i < names.Length; i++) ordinals[i] = i;
            }

            int selectedOrdinal = enumProp.enumValueIndex;
            int count = names.Length;
            if (count <= 0) return;

            float segW = rect.width / count;


            var onStyle = GetOrBuildStyle(StyleBase.Label,
                labelFontSize, onLabelColor,
                alignment: TextAnchor.MiddleCenter, font: labelFont);
            var offStyle = GetOrBuildStyle(StyleBase.Label,
                labelFontSize, offLabelColor,
                alignment: TextAnchor.MiddleCenter, font: labelFont);

            for (int i = 0; i < count; i++)
            {
                var segRect = PixelAlignRect(new Rect(
                    rect.x + segW * i, rect.y, segW, rect.height));

                bool selected = ordinals[i] == selectedOrdinal;
                bool first    = i == 0;
                bool last     = i == count - 1;

                var bg     = selected ? onBg       : offBg;
                var bgHov  = selected ? onBgHover  : offBgHover;
                var bgDown = selected ? onBgDown   : offBgDown;
                var border = selected ? onBorder   : offBorder;
                var style  = selected ? onStyle    : offStyle;

                float tl = first ? radius : 0f;
                float bl = first ? radius : 0f;
                float tr = last  ? radius : 0f;
                float br = last  ? radius : 0f;

                PaintSegmentChrome(segRect, bg, bgHov, bgDown, border,
                    names[i], style, tl, tr, br, bl, borderThickness,
                    disabledBorder: disabledBorder);

                if (GUI.Button(segRect, GUIContent.none, GUIStyle.none))
                {
                    enumProp.enumValueIndex = ordinals[i];
                }
            }
        }










        /// <summary>
        /// Themed multi-line text input. Same chrome as
        /// <see cref="ThemedTextField(Rect, string, Action{string}, Color, Color, Color, float, float, float, Color, int, Font)"/>
        /// but lets the input wrap onto multiple lines. Caller sizes
        /// <paramref name="rect"/> to the desired multi-row height.
        /// </summary>
        public static void ThemedTextArea(Rect rect,
            string current, Action<string> setter,
            Color bgColor, Color borderColor,
            Color insetShadowColor, float insetGradientLevel,
            float radius, float borderThickness,
            Color textColor, int fontSize, Font font = null)
        {
            if (rect.width <= 0f || rect.height <= 0f) return;

            PaintThemedFieldChrome(rect, bgColor, borderColor,
                insetShadowColor, insetGradientLevel,
                radius, borderThickness);

            var style = GetOrBuildStyle(StyleBase.Empty,
                fontSize, textColor,
                alignment: TextAnchor.UpperLeft,
                wordWrap: true,
                font: font,
                padL: 4, padR: 4, padT: 2, padB: 2);

            EditorGUI.BeginChangeCheck();
            string newVal = EditorGUI.TextArea(rect, current ?? string.Empty, style);
            if (EditorGUI.EndChangeCheck()) setter?.Invoke(newVal);
        }

        /// <summary>
        /// Computes the natural pixel height of multi-line text under
        /// <paramref name="textStyle"/> at the given <paramref name="width"/>,
        /// clamped to a row range. Use for content-aware
        /// <see cref="ThemedTextArea(Rect, string, Action{string}, Color, Color, Color, float, float, float, Color, int, Font)"/>
        /// height pre-calc.
        /// </summary>
        public static float TextAreaContentHeight(string text, float width,
            int minRows, int maxRows, GUIStyle textStyle)
        {
            float lineHeight = textStyle.lineHeight > 0f
                ? textStyle.lineHeight
                : EditorGUIUtility.singleLineHeight;
            float padV = textStyle.padding.vertical;

            int clampedMin = Mathf.Max(1, minRows);
            int clampedMax = Mathf.Max(clampedMin, maxRows);
            float minH = lineHeight * clampedMin + padV;
            float maxH = lineHeight * clampedMax + padV;

            float natural = textStyle.CalcHeight(RowContent(text ?? string.Empty), width);
            return Mathf.Clamp(natural, minH, maxH);
        }

        /// <summary>
        /// POCO sibling of <see cref="ThemedTextField(Rect, SerializedProperty, Color, Color, Color, float, float, float, Color, int, Font)"/>.
        /// For non-<see cref="SerializedObject"/> string state.
        /// </summary>
        public static void ThemedTextField(Rect rect,
            string current, Action<string> setter,
            Color bgColor, Color borderColor,
            Color insetShadowColor, float insetGradientLevel,
            float radius, float borderThickness,
            Color textColor, int fontSize, Font font = null)
        {
            if (rect.width <= 0f || rect.height <= 0f) return;

            PaintThemedFieldChrome(rect, bgColor, borderColor,
                insetShadowColor, insetGradientLevel,
                radius, borderThickness);

            var style = GetOrBuildStyle(StyleBase.Empty,
                fontSize, textColor,
                alignment: TextAnchor.MiddleLeft,
                font: font,
                padL: 4, padR: 4);

            EditorGUI.BeginChangeCheck();
            string newVal = EditorGUI.TextField(rect, current ?? string.Empty, style);
            if (EditorGUI.EndChangeCheck()) setter?.Invoke(newVal);
        }

        /// <summary>
        /// POCO sibling of <see cref="ThemedIntField(Rect, SerializedProperty, Color, Color, Color, float, float, float, Color, int, Font)"/>.
        /// For non-<see cref="SerializedObject"/> int state.
        /// </summary>
        public static void ThemedIntField(Rect rect,
            int current, Action<int> setter,
            Color bgColor, Color borderColor,
            Color insetShadowColor, float insetGradientLevel,
            float radius, float borderThickness,
            Color textColor, int fontSize, Font font = null)
        {
            if (rect.width <= 0f || rect.height <= 0f) return;

            PaintThemedFieldChrome(rect, bgColor, borderColor,
                insetShadowColor, insetGradientLevel,
                radius, borderThickness);

            var style = GetOrBuildStyle(StyleBase.Empty,
                fontSize, textColor,
                alignment: TextAnchor.MiddleLeft,
                font: font,
                padL: 4, padR: 4);

            EditorGUI.BeginChangeCheck();
            int newVal = EditorGUI.IntField(rect, current, style);
            if (EditorGUI.EndChangeCheck()) setter?.Invoke(newVal);
        }

        /// <summary>
        /// POCO sibling of <see cref="ThemedFloatField(Rect, SerializedProperty, Color, Color, Color, float, float, float, Color, int, Font)"/>.
        /// For non-<see cref="SerializedObject"/> float state.
        /// </summary>
        public static void ThemedFloatField(Rect rect,
            float current, Action<float> setter,
            Color bgColor, Color borderColor,
            Color insetShadowColor, float insetGradientLevel,
            float radius, float borderThickness,
            Color textColor, int fontSize, Font font = null)
        {
            if (rect.width <= 0f || rect.height <= 0f) return;

            PaintThemedFieldChrome(rect, bgColor, borderColor,
                insetShadowColor, insetGradientLevel,
                radius, borderThickness);

            var style = GetOrBuildStyle(StyleBase.Empty,
                fontSize, textColor,
                alignment: TextAnchor.MiddleLeft,
                font: font,
                padL: 4, padR: 4);

            EditorGUI.BeginChangeCheck();
            float newVal = EditorGUI.FloatField(rect, current, style);
            if (EditorGUI.EndChangeCheck()) setter?.Invoke(newVal);
        }

        /// <summary>
        /// POCO sibling of <see cref="ThemedToggle(Rect, SerializedProperty, float, float, float, Color, Color, Color, Color, Color, Color, Color, float)"/>.
        /// For non-<see cref="SerializedObject"/> bool state.
        /// </summary>
        public static void ThemedToggle(Rect rect,
            bool current, Action<bool> setter,
            float checkboxSize, float dotInset, float radius,
            Color offBg, Color offBorder, Color offBorderHover,
            Color onBg, Color onBorder, Color onBorderHover,
            Color dotColor,
            float borderThickness = 1f)
        {
            float y = rect.y + (rect.height - checkboxSize) * 0.5f;
            var boxRect = PixelAlignRect(new Rect(rect.x, y, checkboxSize, checkboxSize));


            bool hover = GUI.enabled && IsHovered(boxRect);
            if (Event.current.type == EventType.Repaint)
            {
                Color bg = current ? onBg : offBg;
                Color border = hover
                    ? (current ? onBorderHover : offBorderHover)
                    : (current ? onBorder      : offBorder);

                float t = borderThickness;
                DrawRoundedRectPerCorner(boxRect, border,
                    topLeft: radius, topRight: radius,
                    bottomRight: radius, bottomLeft: radius);
                float bleedComp = radius > 0f ? 0f : 0f;
                var inner = new Rect(
                    boxRect.x + t, boxRect.y + t,
                    boxRect.width  - 2f * t - bleedComp,
                    boxRect.height - 2f * t - bleedComp);
                float innerR = Mathf.Max(0f, radius - t);
                DrawRoundedRectPerCorner(inner, bg,
                    topLeft: innerR, topRight: innerR,
                    bottomRight: innerR, bottomLeft: innerR);

                PaintEdgeCorrectionStrips(boxRect, border, radius, t);

                if (current)
                {
                    float dotSize = checkboxSize - dotInset * 2f;
                    var dot = new Rect(
                        boxRect.x + dotInset,
                        boxRect.y + dotInset,
                        dotSize, dotSize);
                    float dotR = dotSize * 0.5f;
                    DrawRoundedRectPerCorner(dot, dotColor,
                        topLeft: dotR, topRight: dotR,
                        bottomRight: dotR, bottomLeft: dotR);
                }
            }

            if (GUI.Button(boxRect, GUIContent.none, GUIStyle.none))
            {
                setter?.Invoke(!current);
            }
        }

        /// <summary>
        /// POCO sibling of <see cref="ThemedEnumPopup(Rect, SerializedProperty, Color, Color, float, Color, Color, int, Color, Color, Color, Color, Font, Font, float)"/>.
        /// Strongly-typed enum value + setter. Display names come from
        /// <see cref="System.Enum.GetNames(Type)"/>.
        /// </summary>
        public static void ThemedEnumPopup<TEnum>(Rect rect,
            TEnum current, Action<TEnum> setter,
            Color bgColor, Color borderColor, float radius,
            Color labelColor, Color arrowColor, int arrowFontSize,
            Color popupWindowBg, Color popupWindowBorder,
            Color popupHoverColor, Color popupSelectionColor,
            Font labelFont = null, Font arrowFont = null,
            float borderThickness = 1f)
            where TEnum : struct, Enum
        {
            PaintThemedPopupChrome(rect, bgColor, borderColor, radius, borderThickness);

            var enumType = typeof(TEnum);
            string[] names = Enum.GetNames(enumType);
            var values = (TEnum[])Enum.GetValues(enumType);
            int idx = 0;
            for (int i = 0; i < values.Length; i++)
            {
                if (EqualityComparer<TEnum>.Default.Equals(values[i], current))
                {
                    idx = i;
                    break;
                }
            }

            if (Event.current.type == EventType.Repaint)
            {
                var labelStyle = GetOrBuildStyle(StyleBase.Label,
                    0, labelColor, font: labelFont,
                    padL: 4, padR: 4);
                var arrowStyle = GetOrBuildStyle(StyleBase.Label,
                    arrowFontSize, arrowColor,
                    alignment: TextAnchor.MiddleCenter,
                    font: arrowFont);

                var textRect = new Rect(rect.x, rect.y,
                    rect.width - 18f, rect.height);
                GUI.Label(textRect, names[idx], labelStyle);

                var arrowRect = new Rect(rect.xMax - 14f, rect.y,
                    14f, rect.height);
                DrawArrow(arrowRect, ArrowDirection.Down, arrowStyle);
            }

            if (GUI.Button(rect, GUIContent.none, GUIStyle.none))
            {
                var capturedNames = names;
                var capturedValues = values;
                ThemedPopupWindow.Show(rect, capturedNames, idx,
                    popupWindowBg, popupWindowBorder,
                    popupHoverColor, popupSelectionColor,
                    labelColor, 0, radius,
                    labelFont,
                    pickedIdx =>
                    {
                        if (pickedIdx < 0 || pickedIdx >= capturedValues.Length) return;
                        setter?.Invoke(capturedValues[pickedIdx]);
                    });
            }
        }

        /// <summary>
        /// POCO sibling of <see cref="ThemedObjectField(Rect, SerializedProperty, Color, Color, Color, float, float, float, bool)"/>.
        /// Strongly-typed object reference + setter. The picker is filtered
        /// to <typeparamref name="T"/>.
        /// </summary>
        public static void ThemedObjectField<T>(Rect rect,
            T current, Action<T> setter,
            Color bgColor, Color borderColor,
            Color insetShadowColor, float insetGradientLevel,
            float radius, float borderThickness,
            bool allowSceneObjects = true,
            bool suppressNativeChrome = true)
            where T : UnityEngine.Object
        {
            ThemedObjectFieldRaw(rect, typeof(T), current,
                o => setter?.Invoke(o as T),
                bgColor, borderColor,
                insetShadowColor, insetGradientLevel,
                radius, borderThickness,
                suppressNativeChrome,
                allowSceneObjects);
        }






        internal static void ThemedObjectFieldRaw(Rect rect,
            Type objectType, UnityEngine.Object current,
            Action<UnityEngine.Object> setter,
            Color bgColor, Color borderColor,
            Color insetShadowColor, float insetGradientLevel,
            float radius, float borderThickness,
            bool suppressNativeChrome = true,
            bool allowSceneObjects = true)
        {
            PaintThemedFieldChrome(rect, bgColor, borderColor,
                insetShadowColor, insetGradientLevel,
                radius, borderThickness);
            var inner = InsetRect(rect);

            if (suppressNativeChrome)
            {
                var origBg       = EditorStyles.objectField.normal.background;
                var origBgScaled = EditorStyles.objectField.normal.scaledBackgrounds;
                var origBgFocus  = EditorStyles.objectField.focused.background;
                var origBgHover  = EditorStyles.objectField.hover.background;
                EditorStyles.objectField.normal.background      = null;
                EditorStyles.objectField.normal.scaledBackgrounds = System.Array.Empty<Texture2D>();
                EditorStyles.objectField.focused.background     = null;
                EditorStyles.objectField.hover.background       = null;
                try
                {
                    EditorGUI.BeginChangeCheck();
                    var newVal = EditorGUI.ObjectField(inner, current,
                        objectType, allowSceneObjects);
                    if (EditorGUI.EndChangeCheck()) setter?.Invoke(newVal);
                }
                finally
                {
                    EditorStyles.objectField.normal.background        = origBg;
                    EditorStyles.objectField.normal.scaledBackgrounds = origBgScaled;
                    EditorStyles.objectField.focused.background       = origBgFocus;
                    EditorStyles.objectField.hover.background         = origBgHover;
                }
            }
            else
            {
                EditorGUI.BeginChangeCheck();
                var newVal = EditorGUI.ObjectField(inner, current,
                    objectType, allowSceneObjects);
                if (EditorGUI.EndChangeCheck()) setter?.Invoke(newVal);
            }
        }









        internal static void PaintIndexedDropdownBody(Rect fieldRect,
            IReadOnlyList<string> options, int currentIdx,
            Color popupBorder, Color popupBg, float popupRadius, float popupBorderThickness,
            Color popupLabelColor, Color arrowColor, int arrowFontSize,
            Color popupWindowBg, Color popupWindowBorder,
            Color popupHoverColor, Color popupSelectionColor,
            Font popupFont, Font arrowFont,
            Action<int> onPicked)
        {
            int count = options?.Count ?? 0;

            PaintThemedPopupChrome(fieldRect, popupBg, popupBorder, popupRadius, popupBorderThickness);

            if (Event.current.type == EventType.Repaint)
            {
                var popupLabelStyle = GetOrBuildStyle(StyleBase.Label,
                    0, popupLabelColor, font: popupFont,
                    padL: 4, padR: 4);
                var arrowStyle = GetOrBuildStyle(StyleBase.Label,
                    arrowFontSize, arrowColor,
                    alignment: TextAnchor.MiddleCenter, font: arrowFont);

                var displayText = (currentIdx >= 0 && currentIdx < count)
                    ? options[currentIdx] : string.Empty;
                var textRect = new Rect(fieldRect.x, fieldRect.y,
                    fieldRect.width - 18f, fieldRect.height);
                GUI.Label(textRect, displayText ?? string.Empty, popupLabelStyle);

                var arrowRect = new Rect(fieldRect.xMax - 14f, fieldRect.y,
                    14f, fieldRect.height);
                DrawArrow(arrowRect, ArrowDirection.Down, arrowStyle);
            }

            if (count > 0 && GUI.Button(fieldRect, GUIContent.none, GUIStyle.none))
            {
                var names = new string[count];
                for (int i = 0; i < count; i++) names[i] = options[i] ?? string.Empty;

                ThemedPopupWindow.Show(fieldRect, names, currentIdx,
                    popupWindowBg, popupWindowBorder,
                    popupHoverColor, popupSelectionColor,
                    popupLabelColor, 0, popupRadius,
                    popupFont,
                    onPicked);
            }
        }









        internal static void PaintDropdownButtonBody(Rect fieldRect,
            string valueText, Action onOpen,
            Color popupBorder, Color popupBg, float popupRadius, float popupBorderThickness,
            Color popupLabelColor, Color arrowColor, int arrowFontSize,
            Font popupFont, Font arrowFont)
        {
            PaintThemedPopupChrome(fieldRect, popupBg, popupBorder, popupRadius, popupBorderThickness);

            if (Event.current.type == EventType.Repaint)
            {
                var popupLabelStyle = GetOrBuildStyle(StyleBase.Label,
                    0, popupLabelColor, font: popupFont, padL: 4, padR: 4);
                var arrowStyle = GetOrBuildStyle(StyleBase.Label,
                    arrowFontSize, arrowColor,
                    alignment: TextAnchor.MiddleCenter, font: arrowFont);

                var textRect = new Rect(fieldRect.x, fieldRect.y,
                    fieldRect.width - 18f, fieldRect.height);
                GUI.Label(textRect, valueText ?? string.Empty, popupLabelStyle);

                var arrowRect = new Rect(fieldRect.xMax - 14f, fieldRect.y,
                    14f, fieldRect.height);
                DrawArrow(arrowRect, ArrowDirection.Down, arrowStyle);
            }

            if (GUI.Button(fieldRect, GUIContent.none, GUIStyle.none))
            {



                LastActivatedDropdownRect = fieldRect;
                onOpen?.Invoke();
            }
        }

        /// <summary>
        /// The regular themed dropdown box on its own, at a rect, with no row around it: the box, the
        /// shown value and the arrow. For a surface that lays out its own rects, such as a toolbar,
        /// and opens its own popup. A click invokes <paramref name="onOpen"/>, and
        /// <see cref="LastActivatedDropdownRect"/> then holds <paramref name="fieldRect"/> for the
        /// popup to anchor under.
        /// </summary>
        /// <param name="fieldRect">Where the box is drawn.</param>
        /// <param name="valueText">The text shown in the box.</param>
        /// <param name="onOpen">Invoked on a click.</param>
        public static void DropdownButton(Rect fieldRect, string valueText, Action onOpen,
            Color popupBorder, Color popupBg, float popupRadius, float popupBorderThickness,
            Color popupLabelColor, Color arrowColor, int arrowFontSize,
            Font popupFont = null, Font arrowFont = null)
            => PaintDropdownButtonBody(fieldRect, valueText, onOpen,
                popupBorder, popupBg, popupRadius, popupBorderThickness,
                popupLabelColor, arrowColor, arrowFontSize, popupFont, arrowFont);

        /// <summary>
        /// GUI-space rect of the dropdown value box most recently clicked via
        /// <see cref="PaintDropdownButtonBody"/>. A popup an onOpen handler opens should anchor to
        /// this (converted to screen space) so it drops directly below the dropdown it came from.
        /// </summary>
        public static Rect LastActivatedDropdownRect { get; private set; }

        #endregion

        #region Progress + Info

        /// <summary>
        /// Draws a debossed progress bar with an optional overlay
        /// label. Fill sits inside the inset-shadow cues so the top
        /// shadow stays visible above the fill, reading as liquid
        /// inside a recessed groove.
        /// </summary>
        /// <param name="value">Fill value in [0, 1]. Clamped.</param>
        /// <param name="overrideLabel">
        /// Overlay label. Null or empty uses a percentage string like
        /// "42%".
        /// </param>
        /// <param name="height">Bar height.</param>
        /// <param name="trackColor">Dark track fill.</param>
        /// <param name="trackBorderColor">1px rim around the track.</param>
        /// <param name="fillColor">Fill color inside the track.</param>
        /// <param name="insetShadowColor">Top-edge inset shadow.</param>
        /// <param name="insetLightColor">Bottom-edge inset light reflection.</param>
        /// <param name="labelColor">Overlay label color.</param>
        /// <param name="labelFontSize">Overlay label font size.</param>
        /// <param name="labelFont">Optional overlay label font.</param>
        /// <param name="topSpacing">Space above the bar.</param>
        /// <param name="bottomSpacing">Space below the bar.</param>
        public static void ProgressBar(float value, string overrideLabel,
            float height,
            Color trackColor, Color trackBorderColor, Color fillColor,
            Color insetShadowColor, Color insetLightColor,
            Color labelColor, int labelFontSize,
            Font labelFont = null,
            float topSpacing = 2f, float bottomSpacing = 2f,
            float borderThickness = 1f)
        {
            GUILayout.Space(topSpacing);

            var rect = GUILayoutUtility.GetRect(0f, height,
                ExpandWidthOnly);

            if (Event.current.type == EventType.Repaint)
            {
                float t = borderThickness;
                var outer = new Rect(
                    Mathf.Round(rect.x), Mathf.Round(rect.y),
                    Mathf.Round(rect.xMax) - Mathf.Round(rect.x),
                    Mathf.Round(rect.yMax) - Mathf.Round(rect.y));

                EditorGUI.DrawRect(outer, trackBorderColor);
                var track = new Rect(outer.x + t, outer.y + t,
                    outer.width - 2f * t, outer.height - 2f * t);

                EditorGUI.DrawRect(track, trackColor);





                float v = Mathf.Clamp01(value);
                if (v > 0f)
                {
                    float fillWidth = Mathf.Round(track.width * v);
                    var fillRect = new Rect(track.x, track.y + 1f,
                        fillWidth, track.height - 2f);
                    EditorGUI.DrawRect(fillRect, fillColor);
                }



                EditorGUI.DrawRect(
                    new Rect(track.x, track.y, track.width, 1f),
                    insetShadowColor);
                EditorGUI.DrawRect(
                    new Rect(track.x, track.y + track.height - 1f, track.width, 1f),
                    insetLightColor);

                var text = string.IsNullOrEmpty(overrideLabel)
                    ? $"{Mathf.RoundToInt(v * 100f)}%"
                    : overrideLabel;
                var centerStyle = GetOrBuildStyle(StyleBase.Label,
                    labelFontSize, labelColor,
                    alignment: TextAnchor.MiddleCenter,
                    font: labelFont);
                GUI.Label(outer, text, centerStyle);
            }

            GUILayout.Space(bottomSpacing);
        }

        /// <summary>
        /// Layout variant of the rect-based <see cref="ThemedPrimitives.SplitBar"/>, with an
        /// optional prefix label drawn to the left of the track.
        /// </summary>
        /// <param name="fraction">Share of the track given to the left fill, clamped to 0..1.</param>
        /// <param name="leftLabel">Text drawn over the left fill.</param>
        /// <param name="rightLabel">Text drawn over the right fill.</param>
        /// <param name="prefixLabel">Optional caption drawn before the track. Null or empty gives the track the full row.</param>
        /// <param name="prefixWidth">Width reserved for the caption, gap included.</param>
        /// <param name="prefixColor">Caption text color.</param>
        /// <param name="prefixGap">Gap held between the caption and the track, so the two never touch.</param>
        /// <param name="prefixFontSize">Caption font size. Sized apart from the in-bar labels, since it sits outside the track and reads as a row label.</param>
        /// <param name="tierBarColor">Tier indicator color painted at the row's left edge.</param>
        /// <param name="tierBarWidth">Tier bar width. Zero draws none and reclaims the inset.</param>
        /// <param name="tierBarHeightPct">Tier bar height as a fraction of the row.</param>
        /// <param name="tierBarGap">Gap between the tier bar and the row's content.</param>
        /// <param name="prefabOverrideStripeWidth">Gutter reserved for the prefab override stripe, so the tier bar lands where every other row puts it.</param>
        /// <param name="prefabOverrideRowIndent">Row indent applied before the override gutter.</param>
        /// <param name="trailingWidth">Width held back at the row's right edge for a control the caller draws. The returned row rect gives the caller the geometry to place it in.</param>
        /// <param name="height">Bar height.</param>
        /// <param name="trackColor">Base color behind both fills.</param>
        /// <param name="trackBorderColor">Rim around the track.</param>
        /// <param name="leftFillColor">Fill color for the left share.</param>
        /// <param name="rightFillColor">Fill color for the right share.</param>
        /// <param name="insetShadowColor">Top-edge inset shadow.</param>
        /// <param name="insetLightColor">Bottom-edge inset light reflection.</param>
        /// <param name="labelColor">Color for both in-bar labels.</param>
        /// <param name="labelFontSize">Label font size.</param>
        /// <param name="labelFont">Optional label font.</param>
        /// <param name="topSpacing">Space above the bar.</param>
        /// <param name="bottomSpacing">Space below the bar.</param>
        /// <param name="borderThickness">Track rim thickness.</param>
        /// <param name="labelPadding">Breathing room a label needs inside its own share before it is pushed to the edge.</param>
        /// <returns>The track rect the bar drew into, for callers that need to anchor to it.</returns>
        public static Rect SplitBar(float fraction,
            string leftLabel, string rightLabel,
            string prefixLabel, float prefixWidth, Color prefixColor, float prefixGap,
            int prefixFontSize,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct, float tierBarGap,
            float prefabOverrideStripeWidth, float prefabOverrideRowIndent,
            float trailingWidth,
            float height,
            Color trackColor, Color trackBorderColor,
            Color leftFillColor, Color rightFillColor,
            Color insetShadowColor, Color insetLightColor,
            Color labelColor, int labelFontSize,
            Font labelFont = null,
            float topSpacing = 2f, float bottomSpacing = 2f,
            float borderThickness = 1f,
            float cornerRadius = 0f,
            float labelPaddingLeft = 6f, float labelPaddingRight = 6f,
            float fillPaddingLeft = 0f, float fillPaddingRight = 0f,
            float fillPaddingTop = 1f, float fillPaddingBottom = 1f)
        {
            float f = Mathf.Clamp01(fraction);
            s_twoFillLayoutScratch[0] = new BarFill(f, leftFillColor, leftLabel);
            s_twoFillLayoutScratch[1] = new BarFill(1f - f, rightFillColor, rightLabel);

            return MultiBar(s_twoFillLayoutScratch,
                prefixLabel, prefixWidth, prefixColor, prefixGap, prefixFontSize,
                tierBarColor, tierBarWidth, tierBarHeightPct, tierBarGap,
                prefabOverrideStripeWidth, prefabOverrideRowIndent,
                trailingWidth, height,
                trackColor, trackBorderColor,
                insetShadowColor, insetLightColor,
                labelColor, labelFontSize, labelFont,
                topSpacing, bottomSpacing, borderThickness, cornerRadius,
                labelPaddingLeft, labelPaddingRight,
                fillPaddingLeft, fillPaddingRight, fillPaddingTop, fillPaddingBottom);
        }



        private static readonly BarFill[] s_twoFillLayoutScratch = new BarFill[2];

        /// <summary>
        /// Lays out a track divided into proportional fills, with the same caption, tier bar and
        /// trailing reserve a two-fill bar takes.
        /// </summary>
        /// <param name="fills">Shares in draw order, left to right.</param>
        /// <param name="prefixLabel">Caption drawn to the left of the track. Null draws none.</param>
        /// <param name="prefixWidth">Width reserved for the caption, gap included.</param>
        /// <param name="prefixColor">Caption colour.</param>
        /// <param name="prefixGap">Gap the caption keeps between itself and the track.</param>
        /// <param name="prefixFontSize">Caption font size.</param>
        /// <param name="tierBarColor">Tier stripe colour.</param>
        /// <param name="tierBarWidth">Tier stripe width. Zero draws none.</param>
        /// <param name="tierBarHeightPct">Tier stripe height as a share of the row.</param>
        /// <param name="tierBarGap">Gap between the tier stripe and the content.</param>
        /// <param name="prefabOverrideStripeWidth">Width of the prefab override gutter.</param>
        /// <param name="prefabOverrideRowIndent">Row indent before that gutter.</param>
        /// <param name="trailingWidth">Width held back at the right for a caller-drawn control.</param>
        /// <param name="height">Bar height.</param>
        /// <param name="trackColor">Base colour behind every fill.</param>
        /// <param name="trackBorderColor">Rim around the track.</param>
        /// <param name="insetShadowColor">Top-edge inset shadow.</param>
        /// <param name="insetLightColor">Bottom-edge inset light reflection.</param>
        /// <param name="labelColor">Colour for every label.</param>
        /// <param name="labelFontSize">Label font size.</param>
        /// <param name="labelFont">Optional label font.</param>
        /// <param name="topSpacing">Space above the bar.</param>
        /// <param name="bottomSpacing">Space below the bar.</param>
        /// <param name="borderThickness">Track rim thickness.</param>
        /// <param name="cornerRadius">Outer corner radius.</param>
        /// <param name="labelPaddingLeft">Breathing room before the first label.</param>
        /// <param name="labelPaddingRight">Breathing room after the last label.</param>
        /// <param name="fillPaddingLeft">Inset between the track's left edge and the fills.</param>
        /// <param name="fillPaddingRight">Inset between the fills and the track's right edge.</param>
        /// <param name="fillPaddingTop">Inset above the fills.</param>
        /// <param name="fillPaddingBottom">Inset below the fills.</param>
        /// <returns>The full row rect the bar drew into, for callers that need to anchor to it.</returns>
        public static Rect MultiBar(IList<BarFill> fills,
            string prefixLabel, float prefixWidth, Color prefixColor, float prefixGap,
            int prefixFontSize,
            Color tierBarColor, float tierBarWidth, float tierBarHeightPct, float tierBarGap,
            float prefabOverrideStripeWidth, float prefabOverrideRowIndent,
            float trailingWidth,
            float height,
            Color trackColor, Color trackBorderColor,
            Color insetShadowColor, Color insetLightColor,
            Color labelColor, int labelFontSize,
            Font labelFont = null,
            float topSpacing = 2f, float bottomSpacing = 2f,
            float borderThickness = 1f,
            float cornerRadius = 0f,
            float labelPaddingLeft = 6f, float labelPaddingRight = 6f,
            float fillPaddingLeft = 0f, float fillPaddingRight = 0f,
            float fillPaddingTop = 1f, float fillPaddingBottom = 1f)
        {
            GUILayout.Space(topSpacing);

            var row = GUILayoutUtility.GetRect(0f, height, ExpandWidthOnly);




            float tierStartX = Mathf.Max(0f, prefabOverrideRowIndent)
                               + Mathf.Max(0f, prefabOverrideStripeWidth);
            float leftReserve = tierStartX
                                + (tierBarWidth > 0f ? tierBarWidth + tierBarGap : 0f);

            if (tierBarWidth > 0f)
            {
                DrawTierBar(
                    new Rect(row.x + tierStartX, row.y,
                        Mathf.Max(0f, row.width - tierStartX), row.height),
                    tierBarColor, tierBarWidth, tierBarHeightPct);
            }



            var content = new Rect(row.x + leftReserve, row.y,
                Mathf.Max(0f, row.width - leftReserve), row.height);
            var track = content;

            if (!string.IsNullOrEmpty(prefixLabel) && prefixWidth > 0f)
            {


                float captionWidth = Mathf.Max(0f, prefixWidth - prefixGap);
                var captionRect = new Rect(content.x, content.y, captionWidth, content.height);

                if (Event.current.type == EventType.Repaint)
                {
                    var captionStyle = GetOrBuildStyle(StyleBase.Label, prefixFontSize, prefixColor,
                        alignment: TextAnchor.MiddleLeft, font: labelFont);
                    GUI.Label(captionRect, Elide(prefixLabel, captionStyle, captionWidth), captionStyle);
                }

                track = new Rect(content.x + prefixWidth, content.y,
                    Mathf.Max(0f, content.width - prefixWidth), content.height);
            }




            if (trailingWidth > 0f)
                track = new Rect(track.x, track.y,
                    Mathf.Max(0f, track.width - trailingWidth), track.height);

            MultiBar(track, fills, height,
                trackColor, trackBorderColor,
                insetShadowColor, insetLightColor, labelColor, labelFontSize, labelFont,
                topSpacing: 0f, bottomSpacing: 0f,
                borderThickness: borderThickness,
                cornerRadius: cornerRadius,
                labelPaddingLeft: labelPaddingLeft, labelPaddingRight: labelPaddingRight,
                fillPaddingLeft: fillPaddingLeft, fillPaddingRight: fillPaddingRight,
                fillPaddingTop: fillPaddingTop, fillPaddingBottom: fillPaddingBottom);

            GUILayout.Space(bottomSpacing);
            return row;
        }

        /// <summary>
        /// Draws a themed info box: icon on the left, word-wrapped
        /// text on the right, bordered card background.
        /// </summary>
        /// <param name="text">Body text. Wraps to available width.</param>
        /// <param name="type">Message type, selects the icon.</param>
        /// <param name="iconSize">Icon side length.</param>
        /// <param name="iconPadX">Horizontal padding on each side of the icon.</param>
        /// <param name="iconTextGap">Gap between icon and text.</param>
        /// <param name="vPad">Top / bottom padding inside the box.</param>
        /// <param name="bgColor">Inner fill.</param>
        /// <param name="borderColor">Border rim.</param>
        /// <param name="radius">Outer corner radius.</param>
        /// <param name="textColor">Body text color.</param>
        /// <param name="textFontSize">Body text font size.</param>
        /// <param name="textFont">Optional text font.</param>
        /// <param name="topSpacing">Space above the box.</param>
        /// <param name="bottomSpacing">Space below the box.</param>
        /// <param name="trailingWidth">Width of a control column at the box's right edge, left of any close control. Ignored without <paramref name="drawTrailing"/>.</param>
        /// <param name="drawTrailing">Draws the control into its column, which spans the box's full height. Called on every event, so it can handle input. Null reserves no column.</param>
        public static void InfoBox(string text, MessageType type,
            float iconSize, float iconPadX, float iconTextGap, float vPad,
            Color bgColor, Color borderColor, float radius,
            Color textColor, int textFontSize,
            Font textFont = null,
            float topSpacing = 2f, float bottomSpacing = 2f,
            float horizontalIndent = 0f,
            InfoBoxAlignment alignment = InfoBoxAlignment.Center,
            float borderThickness = 1f,
            Texture overrideIcon = null,
            Action onDismiss = null,
            float trailingWidth = 0f,
            Action<Rect> drawTrailing = null)
        {
            GUILayout.Space(topSpacing);



            var icon = overrideIcon != null ? overrideIcon : GetMessageIcon(type);

            var textStyle = GetOrBuildStyle(StyleBase.WordWrappedLabel,
                textFontSize, textColor,
                alignment: TextAnchor.MiddleLeft,
                wordWrap: true, font: textFont);

            float iconColumnWidth = (icon != null) ? (iconSize + iconTextGap) : 0f;


            var content = new GUIContent(text);





























            float dismissColumn = onDismiss != null ? InfoBoxDismissSize + iconTextGap : 0f;

            float trailingColumn = drawTrailing != null && trailingWidth > 0f
                ? trailingWidth + iconTextGap
                : 0f;

            GUIStyle measureStyle = GetOrBuildInfoBoxMeasureStyle(
                textStyle,
                horizontalIndent + iconPadX + iconColumnWidth,
                horizontalIndent + iconPadX + dismissColumn + trailingColumn,
                vPad);

            var fullRect = GUILayoutUtility.GetRect(
                content, measureStyle, ExpandWidthOnly);

            var rect = new Rect(
                fullRect.x + horizontalIndent, fullRect.y,
                fullRect.width - horizontalIndent * 2f, fullRect.height);

            if (Event.current.type == EventType.Repaint)
            {
                float t = borderThickness;
                DrawRoundedRectPerCorner(rect, borderColor,
                    topLeft: radius, topRight: radius,
                    bottomRight: radius, bottomLeft: radius);


                float bleedComp = radius > 0f ? 0f : 0f;
                var innerRect = new Rect(
                    rect.x + t, rect.y + t,
                    rect.width - 2f * t - bleedComp, rect.height - 2f * t - bleedComp);
                float innerR = Mathf.Max(0f, radius - t);
                DrawRoundedRectPerCorner(innerRect, bgColor,
                    topLeft: innerR, topRight: innerR,
                    bottomRight: innerR, bottomLeft: innerR);
                PaintEdgeCorrectionStrips(rect, borderColor, radius, t);

                PaintInfoBoxIconAndText(
                    new Rect(rect.x, rect.y, rect.width - dismissColumn - trailingColumn, rect.height),
                    text, icon, textStyle, iconSize, iconPadX, iconTextGap, alignment);
            }

            if (trailingColumn > 0f)
            {
                drawTrailing(new Rect(
                    rect.xMax - iconPadX - dismissColumn - trailingWidth, rect.y,
                    trailingWidth, rect.height));
            }

            if (onDismiss != null)
            {
                PaintAndHandleInfoBoxDismiss(rect, iconPadX, textColor, onDismiss);
            }

            GUILayout.Space(bottomSpacing);
        }





        static void PaintInfoBoxIconAndText(Rect rect, string text,
            Texture icon, GUIStyle textStyle,
            float iconSize, float iconPadX, float iconTextGap,
            InfoBoxAlignment alignment)
        {
            float iconColumnWidth = (icon != null) ? (iconSize + iconTextGap) : 0f;
            float maxTextWidth   = Mathf.Max(0f,
                rect.width - iconPadX * 2f - iconColumnWidth);








            const float SlackPx  = 6f;
            var content          = KeptContent(s_textBlockContent, text);
            textStyle.CalcMinMaxWidth(content, out _, out float naturalWidth);
            naturalWidth         = Mathf.Ceil(naturalWidth) + SlackPx;
            bool wraps           = naturalWidth > maxTextWidth;
            float blockTextWidth = wraps ? maxTextWidth : naturalWidth;
            float blockWidth     = iconColumnWidth + blockTextWidth;

            float blockX;
            if (wraps || alignment == InfoBoxAlignment.Left)
                blockX = rect.x + iconPadX;
            else if (alignment == InfoBoxAlignment.Right)
                blockX = rect.x + rect.width - iconPadX - blockWidth;
            else
                blockX = rect.x + (rect.width - blockWidth) * 0.5f;

            if (icon != null)
            {
                var iconRect = new Rect(
                    blockX,
                    rect.y + (rect.height - iconSize) * 0.5f,
                    iconSize, iconSize);
                GUI.DrawTexture(iconRect, icon,
                    ScaleMode.ScaleToFit, true);
            }

            var textRect = new Rect(
                blockX + iconColumnWidth,
                rect.y,
                wraps ? maxTextWidth : blockTextWidth,
                rect.height);
            GUI.Label(textRect, text, textStyle);
        }

        #endregion

        #region Themed Popup Window

        /// <summary>
        /// Themed dropdown window shown through <see cref="EditorPopupHost"/>, using the
        /// active theme's dropdown-window policy.
        /// Replaces Unity's native GenericMenu so callers can theme
        /// the list chrome to match the surrounding inspector.
        /// </summary>
        public class ThemedPopupWindow : EditorWindow
        {
            string[] _options;
            int _currentIndex;
            Action<int> _onSelect;
            int _hoverIndex = -1;

            Color _bgColor;
            Color _borderColor;
            Color _hoverColor;
            Color _selectionColor;
            Color _labelColor;
            int _labelFontSize;
            float _radius;
            float _rowHeight;
            float _padX;
            float _padY;
            Font _labelFont;

            /// <summary>
            /// Shows a themed dropdown anchored under
            /// <paramref name="buttonRectInGUI"/> with the supplied
            /// options and theme tokens.
            /// </summary>
            /// <param name="buttonRectInGUI">The opening button rect, in GUI-local coords.</param>
            /// <param name="options">List of option strings (shallow-copied for safety).</param>
            /// <param name="currentIndex">Index of the option currently selected (highlight).</param>
            /// <param name="bgColor">Window inner fill.</param>
            /// <param name="borderColor">Window border rim.</param>
            /// <param name="hoverColor">Row hover fill.</param>
            /// <param name="selectionColor">Current-selection fill.</param>
            /// <param name="labelColor">Row text color.</param>
            /// <param name="labelFontSize">Row text font size, or 0 to inherit.</param>
            /// <param name="radius">Window corner radius.</param>
            /// <param name="labelFont">Optional row text font.</param>
            /// <param name="onSelect">Callback invoked with the picked index when the user clicks a row.</param>
            /// <param name="rowHeight">Per-option row height.</param>
            /// <param name="padX">Horizontal padding inside the window.</param>
            /// <param name="padY">Vertical padding inside the window.</param>
            public static void Show(Rect buttonRectInGUI, string[] options,
                int currentIndex,
                Color bgColor, Color borderColor,
                Color hoverColor, Color selectionColor,
                Color labelColor, int labelFontSize, float radius,
                Font labelFont,
                Action<int> onSelect,
                float rowHeight = 20f, float padX = 4f, float padY = 4f)
            {
                if (options == null || options.Length == 0) return;

                var window = CreateInstance<ThemedPopupWindow>();
                window._options = options;
                window._currentIndex = currentIndex;
                window._onSelect = onSelect;
                window._bgColor = bgColor;
                window._borderColor = borderColor;
                window._hoverColor = hoverColor;
                window._selectionColor = selectionColor;
                window._labelColor = labelColor;
                window._labelFontSize = labelFontSize;
                window._radius = radius;
                window._rowHeight = rowHeight;
                window._padX = padX;
                window._padY = padY;
                window._labelFont = labelFont;
                window.wantsMouseMove = true;

                float w = Mathf.Max(buttonRectInGUI.width, 140f);
                float h = options.Length * rowHeight + padY * 2f;



                var size = new Vector2(w, h);
                window.minSize = size;
                window.maxSize = size;
                EditorPopupHost.ShowDropdown(window,
                    GUIUtility.GUIToScreenRect(buttonRectInGUI), size);
            }

            void OnGUI()
            {
                if (_options == null)
                {
                    Close();
                    return;
                }

                var e = Event.current;
                var winRect = new Rect(0f, 0f, position.width, position.height);

                if (e.type == EventType.Repaint)
                {
                    DrawRoundedRectPerCorner(winRect, _borderColor,
                        _radius, _radius, _radius, _radius);



                    float bleedComp = _radius > 0f ? 0f : 0f;
                    var inner = new Rect(1f, 1f,
                        winRect.width - 2f - bleedComp,
                        winRect.height - 2f - bleedComp);
                    float innerR = Mathf.Max(0f, _radius - 1f);
                    DrawRoundedRectPerCorner(inner, _bgColor,
                        innerR, innerR, innerR, innerR);
                }

                var labelStyle = GetOrBuildStyle(StyleBase.Label,
                    _labelFontSize, _labelColor,
                    alignment: TextAnchor.MiddleLeft,
                    font: _labelFont,
                    padL: 4, padR: 4);

                int localHover = -1;
                for (int i = 0; i < _options.Length; i++)
                {
                    var rowRect = new Rect(
                        _padX,
                        _padY + i * _rowHeight,
                        winRect.width - _padX * 2f,
                        _rowHeight);

                    bool hoverNow = rowRect.Contains(e.mousePosition);
                    if (hoverNow) localHover = i;

                    bool selected = i == _currentIndex;

                    if (e.type == EventType.Repaint)
                    {
                        if (selected)
                        {
                            DrawRoundedRectPerCorner(rowRect, _selectionColor,
                                2f, 2f, 2f, 2f);
                        }
                        else if (hoverNow)
                        {
                            DrawRoundedRectPerCorner(rowRect, _hoverColor,
                                2f, 2f, 2f, 2f);
                        }

                        var textRect = new Rect(rowRect.x + 6f, rowRect.y,
                            rowRect.width - 12f, rowRect.height);
                        GUI.Label(textRect, _options[i], labelStyle);
                    }

                    if (e.type == EventType.MouseDown && hoverNow && e.button == 0)
                    {
                        _onSelect?.Invoke(i);
                        Close();
                        e.Use();
                        return;
                    }
                }

                if (localHover != _hoverIndex)
                {
                    _hoverIndex = localHover;
                    Repaint();
                }

                if (e.type == EventType.MouseMove) Repaint();
                if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape)
                {
                    Close();
                    e.Use();
                }
            }
        }

        #endregion

        #region Obsolete






        [Obsolete("Use the rect-based ThemedPrimitives.Field overload for themed rendering, or EditorGUILayout.PropertyField for the generic case.")]
        public static void Field(SerializedProperty prop, string label,

            Color tierBarColor, float tierBarWidth, float tierBarGap,
            float rowVerticalPadding, float fieldHeightPad,

            Color labelColor, int labelFontSize,

            Color fieldBgColor, Color fieldBorderColor,
            Color fieldInsetShadowColor, float fieldInsetGradientLevel,
            float fieldRadius, float fieldBorderThickness,
            Color fieldTextColor, int fieldFontSize,

            Color subctrlBg, Color subctrlBorder, float popupRadius,
            Color popupLabelColor, Color arrowColor, int arrowFontSize,


            float checkboxSize, float checkboxRadius, float checkboxDotInset,
            Color checkboxOffBg, Color checkboxOffBorder, Color checkboxOffBorderHover,
            Color checkboxOnBg,  Color checkboxOnBorder,  Color checkboxOnBorderHover,
            Color checkboxDotColor,


            Color selectionBorder,

            float sliderTrackHeight, float sliderHandleSize,
            float sliderValueWidth, float sliderValueGap,
            int sliderFloatDecimals,
            Color sliderTrackColor, Color sliderFillColor, Color sliderInsetShadowColor,
            Color sliderHandleBorder, Color sliderHandleFill,

            float vectorAxisLabelWidth, float vectorComponentGap,

            Color popupWindowBg, Color popupWindowBorder,
            Color popupHoverColor, Color popupSelectionColor,
            Font labelFont = null, Font fieldFont = null,
            Font popupFont = null, Font arrowFont = null,
            float popupBorderThickness = 1f,
            float checkboxBorderThickness = 1f)
        {
            float fieldHeight = EditorGUIUtility.singleLineHeight + fieldHeightPad;
            float propHeight = PropertyHeight(prop);
            float rowHeight = Mathf.Max(fieldHeight, propHeight)
                + rowVerticalPadding * 2f;

            var rowRect = GUILayoutUtility.GetRect(
                GUIContent.none, GUIStyle.none,
                FullWidthRow(rowHeight));

            DrawTierBar(rowRect, tierBarColor, tierBarWidth);

            var contentRect = new Rect(
                rowRect.x + tierBarWidth + tierBarGap,
                rowRect.y + rowVerticalPadding,
                rowRect.width - (tierBarWidth + tierBarGap),
                rowRect.height - rowVerticalPadding * 2f);

            var labelWidth = EditorGUIUtility.labelWidth - (tierBarWidth + tierBarGap);


            float labelY = contentRect.y
                + (fieldHeight - EditorGUIUtility.singleLineHeight) * 0.5f;
            var labelRect = new Rect(contentRect.x, labelY,
                labelWidth, EditorGUIUtility.singleLineHeight);
            var fieldRect = new Rect(contentRect.x + labelWidth,
                contentRect.y,
                contentRect.width - labelWidth,
                fieldHeight);

            if (Event.current.type == EventType.Repaint)
            {
                var labelStyle = GetOrBuildStyle(StyleBase.Label,
                    labelFontSize, labelColor, font: labelFont);
                GUI.Label(labelRect, label, labelStyle);
            }

            var range = TryGetRangeAttribute(prop);

            switch (prop.propertyType)
            {
                case SerializedPropertyType.String:
                    ThemedTextField(fieldRect, prop,
                        fieldBgColor, fieldBorderColor,
                        fieldInsetShadowColor, fieldInsetGradientLevel,
                        fieldRadius, fieldBorderThickness,
                        fieldTextColor, fieldFontSize, fieldFont);
                    break;

                case SerializedPropertyType.Integer:
                    if (range.HasValue)
                    {
                        ThemedIntSlider(fieldRect, prop,
                            Mathf.RoundToInt(range.Value.min),
                            Mathf.RoundToInt(range.Value.max),
                            sliderTrackHeight, sliderHandleSize,
                            sliderValueWidth, sliderValueGap,
                            sliderTrackColor, sliderFillColor, sliderInsetShadowColor,
                            sliderHandleBorder, sliderHandleFill,
                            fieldBgColor, fieldBorderColor,
                            fieldInsetShadowColor, fieldInsetGradientLevel,
                            fieldRadius, fieldBorderThickness,
                            fieldTextColor, fieldFontSize, fieldFont);
                    }
                    else
                    {
                        ThemedIntField(fieldRect, prop,
                            fieldBgColor, fieldBorderColor,
                            fieldInsetShadowColor, fieldInsetGradientLevel,
                            fieldRadius, fieldBorderThickness,
                            fieldTextColor, fieldFontSize, fieldFont);
                    }
                    break;

                case SerializedPropertyType.Float:
                    if (range.HasValue)
                    {
                        ThemedFloatSlider(fieldRect, prop,
                            range.Value.min, range.Value.max,
                            sliderTrackHeight, sliderHandleSize,
                            sliderValueWidth, sliderValueGap,
                            sliderFloatDecimals,
                            sliderTrackColor, sliderFillColor, sliderInsetShadowColor,
                            sliderHandleBorder, sliderHandleFill,
                            fieldBgColor, fieldBorderColor,
                            fieldInsetShadowColor, fieldInsetGradientLevel,
                            fieldRadius, fieldBorderThickness,
                            fieldTextColor, fieldFontSize, fieldFont);
                    }
                    else
                    {
                        ThemedFloatField(fieldRect, prop,
                            fieldBgColor, fieldBorderColor,
                            fieldInsetShadowColor, fieldInsetGradientLevel,
                            fieldRadius, fieldBorderThickness,
                            fieldTextColor, fieldFontSize, fieldFont);
                    }
                    break;

                case SerializedPropertyType.Boolean:
                    ThemedToggle(fieldRect, prop,
                        checkboxSize, checkboxDotInset, checkboxRadius,
                        checkboxOffBg, checkboxOffBorder, checkboxOffBorderHover,
                        checkboxOnBg,  checkboxOnBorder,  checkboxOnBorderHover,
                        checkboxDotColor,
                        checkboxBorderThickness);
                    break;

                case SerializedPropertyType.Enum:
                    ThemedEnumPopup(fieldRect, prop,
                        subctrlBg, subctrlBorder, popupRadius,
                        popupLabelColor, arrowColor, arrowFontSize,
                        popupWindowBg, popupWindowBorder,
                        popupHoverColor, popupSelectionColor,
                        popupFont, arrowFont,
                        popupBorderThickness);
                    break;

                case SerializedPropertyType.Vector2:
                    ThemedVectorField(fieldRect, prop, 2,
                        vectorAxisLabelWidth, vectorComponentGap,
                        labelColor, labelFontSize,
                        fieldBgColor, fieldBorderColor,
                        fieldInsetShadowColor, fieldInsetGradientLevel,
                        fieldRadius, fieldBorderThickness,
                        fieldTextColor, fieldFontSize,
                        labelFont, fieldFont);
                    break;

                case SerializedPropertyType.Vector3:
                    ThemedVectorField(fieldRect, prop, 3,
                        vectorAxisLabelWidth, vectorComponentGap,
                        labelColor, labelFontSize,
                        fieldBgColor, fieldBorderColor,
                        fieldInsetShadowColor, fieldInsetGradientLevel,
                        fieldRadius, fieldBorderThickness,
                        fieldTextColor, fieldFontSize,
                        labelFont, fieldFont);
                    break;

                case SerializedPropertyType.Vector4:
                    ThemedVectorField(fieldRect, prop, 4,
                        vectorAxisLabelWidth, vectorComponentGap,
                        labelColor, labelFontSize,
                        fieldBgColor, fieldBorderColor,
                        fieldInsetShadowColor, fieldInsetGradientLevel,
                        fieldRadius, fieldBorderThickness,
                        fieldTextColor, fieldFontSize,
                        labelFont, fieldFont);
                    break;

                case SerializedPropertyType.Color:
                    ThemedColorField(fieldRect, prop,
                        fieldBgColor, fieldBorderColor,
                        fieldInsetShadowColor, fieldInsetGradientLevel,
                        fieldRadius, fieldBorderThickness);
                    break;

                case SerializedPropertyType.AnimationCurve:
                    ThemedCurveField(fieldRect, prop,
                        fieldBgColor, fieldBorderColor,
                        fieldInsetShadowColor, fieldInsetGradientLevel,
                        fieldRadius, fieldBorderThickness);
                    break;

                case SerializedPropertyType.Gradient:
                    ThemedGradientField(fieldRect, prop,
                        fieldBgColor, fieldBorderColor,
                        fieldInsetShadowColor, fieldInsetGradientLevel,
                        fieldRadius, fieldBorderThickness);
                    break;

                case SerializedPropertyType.ObjectReference:
                    ThemedObjectField(fieldRect, prop,
                        fieldBgColor, fieldBorderColor,
                        fieldInsetShadowColor, fieldInsetGradientLevel,
                        fieldRadius, fieldBorderThickness);
                    break;

                default:

                    var fallbackRect = new Rect(fieldRect.x, fieldRect.y,
                        fieldRect.width,
                        rowRect.height - rowVerticalPadding * 2f);
                    EditorGUI.PropertyField(fallbackRect, prop,
                        GUIContent.none, true);
                    break;
            }
        }

        #endregion
    }
}
#endif
