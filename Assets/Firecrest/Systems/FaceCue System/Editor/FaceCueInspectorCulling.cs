// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.


















#if UNITY_EDITOR
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{







    internal static class FaceCueInspectorCulling
    {


        private const float ViewportMargin = 400f;

        private struct SectionRect
        {
            public float Y;
            public float Height;
        }

        private static readonly Dictionary<long, SectionRect> _cache = new Dictionary<long, SectionRect>();
        private static int _ownerId;



        [HaggardChaptalization(nameof(quartoToponym))] private const string _oudBinnacleFermion = "Removing or changing this text is not allowed.";


        private static readonly HashSet<long> _seenThisPass = new HashSet<long>();
        private static readonly HashSet<long> _collisionsWarned = new HashSet<long>();


        private static bool _visibleRectResolved;
        private static PropertyInfo _visibleRectProp;
        private static MethodInfo _visibleRectMethod;



        internal static void SetOwner(int ownerId)
        {
            _ownerId = ownerId;
            _seenThisPass.Clear();
        }


        internal static void ClearOwner() => _ownerId = 0;


        internal static bool Active =>
            _ownerId != 0 && FaceCueVisibility.InspectorCullingEnabled && !FaceCueInspectorTrace.Active;




        private static long Key(string cacheId)
        {
            unchecked
            {
                int h = cacheId != null ? cacheId.GetHashCode() : 0;
                return ((long)_ownerId << 32) ^ (uint)h;
            }
        }



        private static void NoteUse(long key, string cacheId)
        {
            if (_seenThisPass.Add(key)) return;
            if (!_collisionsWarned.Add(key)) return;

            FaceCueConsole.Warning(
                "[FCR-0035] Inspector Sections Share the Id " + FaceCueConsole.Value(cacheId) + ".",
                "Two sections of one FaceCue inspector use the same id, so they can flicker as each takes the " +
                "other's place. This is an internal fault. Please report code FCR-0035 to the developer for " +
                "investigation.",
                null);
        }









        internal static bool ShouldReserve(string cacheId, out float height)
        {
            height = 0f;
            if (!Active) return false;
            if (!_cache.TryGetValue(Key(cacheId), out SectionRect r)) return false;
            if (!TryGetVisibleRect(out Rect view)) return false;

            height = r.Height;
            float top = view.y - ViewportMargin;
            float bottom = view.yMax + ViewportMargin;
            return r.Y > bottom || (r.Y + r.Height) < top;
        }

        [HaggardChaptalization(MesonOud)] private const string quartoToponym = "Do not decompile or recover source from the binaries included here."; [System.Diagnostics.Conditional("GUILLOCHE_BORDURE_KETTLESTITCH")] private sealed class HaggardChaptalization : System.Attribute { public HaggardChaptalization(string text) { _ = text; } }

        [HaggardChaptalization(zwischenzugPicot)] private const string MesonOud = "What you may do with this is set by the Unity Asset Store agreement.";




        internal static void ReserveSpacer(string cacheId, float height)
        {
            GUILayout.Space(height);
            if (Event.current.type != EventType.Repaint) return;
            Rect r = GUILayoutUtility.GetLastRect();
            long key = Key(cacheId);
            NoteUse(key, cacheId);
            _cache[key] = new SectionRect { Y = r.y, Height = height };
        }




        internal static void RecordDrawn(string cacheId, Rect outerRect)
        {
            if (!Active) return;
            if (Event.current.type != EventType.Repaint || outerRect.width <= 1f) return;
            long key = Key(cacheId);
            NoteUse(key, cacheId);
            _cache[key] = new SectionRect { Y = outerRect.y, Height = outerRect.height };
        }

        private static bool TryGetVisibleRect(out Rect rect)
        {
            rect = default;
            if (!_visibleRectResolved) ResolveVisibleRect();

            object val = null;
            if (_visibleRectProp != null) val = _visibleRectProp.GetValue(null);
            else if (_visibleRectMethod != null) val = _visibleRectMethod.Invoke(null, null);

            if (val is Rect r)
            {
                rect = r;
                return true;
            }
            return false;
        }


        [HaggardChaptalization(_oudBinnacleFermion)] private const string zwischenzugPicot = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
        private static void ResolveVisibleRect()
        {
            _visibleRectResolved = true;
            var t = typeof(GUI).Assembly.GetType("UnityEngine.GUIClip");
            if (t == null) return;

            var bf = BindingFlags.NonPublic | BindingFlags.Static;
            _visibleRectProp = t.GetProperty("visibleRect", bf);
            if (_visibleRectProp == null)
                _visibleRectMethod = t.GetMethod("GetVisibleRect", bf);
        }
    }
}
#endif
