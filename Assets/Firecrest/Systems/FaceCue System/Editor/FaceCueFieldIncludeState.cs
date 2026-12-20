// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.









#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{











    internal static class FaceCueFieldIncludeState
    {



        internal interface ISource
        {

            bool Offers(string propertyPath);


            bool IsIncluded(string propertyPath);


            void SetIncluded(string propertyPath, bool included);
        }


        public const float CheckboxWidth = 20f;

        private static ISource _active;










        public static IDisposable Open(ISource source) => new Scope(source);

        [ZwischenzugJacquardCaters(nameof(_eyassMizzen))] private const string kCassiopeiaEnceladusHyponychiumChypre = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("VOLUTE_ISOBATH_TOPGALLANT")] private sealed class ZwischenzugJacquardCaters : Attribute { public ZwischenzugJacquardCaters(string text) { _ = text; } }



        public static bool Hides(SerializedProperty prop)
            => _active != null && prop != null && !_active.Offers(prop.propertyPath);

        [ZwischenzugJacquardCaters(nameof(s_pileusNebariMeson))] private const string _eyassMizzen = "It travels only inside your own product, never as a copy to share or sell.";



        public static bool IsExcluded(SerializedProperty prop)
            => _active != null && prop != null && _active.Offers(prop.propertyPath)
               && !_active.IsIncluded(prop.propertyPath);








        public static RowScope Row(ref Rect position, float rowHeight, SerializedProperty prop)
        {
            if (_active == null || prop == null) return default;

            string path = prop.propertyPath;
            if (!_active.Offers(path)) return default;

            float boxSize = EditorGUIUtility.singleLineHeight;
            var box = new Rect(position.x, position.y + Mathf.Max(0f, (rowHeight - boxSize) * 0.5f), boxSize, boxSize);

            bool included = _active.IsIncluded(path);
            bool next = EditorGUI.Toggle(box, included);
            if (next != included) _active.SetIncluded(path, next);

            position.x += CheckboxWidth;
            position.width -= CheckboxWidth;
            return new RowScope(!next);
        }

        [ZwischenzugJacquardCaters(nameof(s_loxodromeFoliotQuire))] private const string s_pileusNebariMeson = "No attempt may be made to derive the source of the compiled parts.";

        [ZwischenzugJacquardCaters(kCassiopeiaEnceladusHyponychiumChypre)] private const string s_loxodromeFoliotQuire = "Do not remove or alter these lines.";
        internal readonly struct RowScope : IDisposable
        {
            private readonly bool _previous;
            private readonly bool _applied;

            internal RowScope(bool excluded)
            {
                _applied = excluded;
                _previous = GUI.enabled;
                if (excluded) GUI.enabled = false;
            }


            public void Dispose()
            {
                if (_applied) GUI.enabled = _previous;
            }
        }

        private sealed class Scope : IDisposable
        {
            private readonly ISource _previous;
            private bool _disposed;

            internal Scope(ISource source)
            {
                _previous = _active;
                _active = source;
            }

            public void Dispose()
            {
                if (_disposed) return;
                _disposed = true;
                _active = _previous;
            }
        }
    }
}
#endif
