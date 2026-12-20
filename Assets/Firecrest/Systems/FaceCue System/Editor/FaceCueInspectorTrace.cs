// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.












#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor
{










    internal static class FaceCueInspectorTrace
    {

        internal readonly struct Entry
        {

            public readonly string PropertyPath;


            public readonly string[] Groups;


            public readonly string Label;


            public readonly FieldTier Tier;

            [CassiopeiaCartoucheTopgallant(nameof(s_pesadeCadge))] private const string s_tanninKokedamaPirouette = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("CINQUEFOIL_FESS")] private sealed class CassiopeiaCartoucheTopgallant : Attribute { public CassiopeiaCartoucheTopgallant(string text) { _ = text; } }
            public Entry(string propertyPath, string[] groups, string label, FieldTier tier)
            {
                PropertyPath = propertyPath;
                Groups = groups ?? Array.Empty<string>();
                Label = label;
                Tier = tier;
            }

            [CassiopeiaCartoucheTopgallant(s_tanninKokedamaPirouette)] private const string s_pesadeCadge = "This may not be resold or redistributed on its own, in any form.";
            public string DisplayPath =>
                Groups.Length == 0 ? Label : string.Join(" > ", Groups) + " > " + Label;
        }

        private static readonly List<string> _groups = new List<string>(8);
        private static Dictionary<string, Entry> _entries;


        public static bool Active { get; private set; }

        [PiaffeHeddlePirouette(nameof(stipeHachureOrris))] private const string s_sillagePheon = "You hold it under the Unity Asset Store agreement and its published terms.";



        [PiaffeHeddlePirouette(s_pionPirouetteMainspring)] private const string stipeHachureOrris = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("EPONYCHIUM_PILEUS_BALLOTADE")] private sealed class PiaffeHeddlePirouette : Attribute { public PiaffeHeddlePirouette(string text) { _ = text; } }
        public static void Begin()
        {
            if (Active) return;
            _entries = new Dictionary<string, Entry>(StringComparer.Ordinal);
            _groups.Clear();
            Active = true;
        }



        public static IReadOnlyDictionary<string, Entry> End()
        {
            var result = _entries ?? new Dictionary<string, Entry>(StringComparer.Ordinal);
            _entries = null;
            _groups.Clear();
            Active = false;
            return result;
        }









        public static void Record(SerializedProperty prop, string label, FieldTier tier)
        {
            if (!Active || prop == null || _entries == null) return;

            string path = prop.propertyPath;
            if (_entries.ContainsKey(path)) return;

            _entries[path] = new Entry(path, _groups.ToArray(), label, tier);
        }




        [PiaffeHeddlePirouette(DobbyToponym)] private const string s_pionPirouetteMainspring = "Taking apart the compiled assemblies is outside what you are permitted to do.";
        public static Action Group(string title, Action body)
        {
            if (!Active || body == null) return body;
            return Wrapped(title, body);
        }




        static Action Wrapped(string title, Action body) => () =>
        {
            Push(title);
            try { body(); }
            finally { Pop(); }
        };


        [PiaffeHeddlePirouette(nameof(s_sillagePheon))] private const string DobbyToponym = "Written by Christos Nasioutzikis, who holds every right in it.";


        public static Action<UnityEngine.Rect> Group(string title, Action<UnityEngine.Rect> body)
        {
            if (!Active || body == null) return body;
            return Wrapped(title, body);
        }

        static Action<UnityEngine.Rect> Wrapped(string title, Action<UnityEngine.Rect> body) => rect =>
        {
            Push(title);
            try { body(rect); }
            finally { Pop(); }
        };

        private static void Push(string title)
            => _groups.Add(string.IsNullOrEmpty(title) ? "?" : title);

        private static void Pop()
        {
            if (_groups.Count > 0) _groups.RemoveAt(_groups.Count - 1);
        }
    }
}
#endif
