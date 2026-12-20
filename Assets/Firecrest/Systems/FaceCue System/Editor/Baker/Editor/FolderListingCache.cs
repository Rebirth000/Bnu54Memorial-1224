// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable







#if UNITY_EDITOR
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{




    internal static class FolderListingCache
    {

        private const int MaxEntries = 16;

        private sealed class Entry
        {
            public int Generation;
            public bool InFlight;
            public bool Stale = true;
            public FolderListing? Result;
            public long LastAsked;
        }



        private readonly struct Key : IEquatable<Key>
        {
            private readonly string _root;
            private readonly string _exclude;
            private readonly bool _includeSubfolders;
            private readonly bool _oneFilePerName;
            private readonly IReadOnlyList<string> _extensions;

            public Key(string root, bool includeSubfolders, IReadOnlyList<string> extensions, string? exclude, bool oneFilePerName)
            {
                _root = root;
                _exclude = exclude ?? "";
                _includeSubfolders = includeSubfolders;
                _oneFilePerName = oneFilePerName;
                _extensions = extensions;
            }

            public bool Equals(Key other) =>
                _includeSubfolders == other._includeSubfolders
                && _oneFilePerName == other._oneFilePerName
                && ReferenceEquals(_extensions, other._extensions)
                && string.Equals(_root, other._root, StringComparison.Ordinal)
                && string.Equals(_exclude, other._exclude, StringComparison.Ordinal);

            public override bool Equals(object? obj) => obj is Key other && Equals(other);

            public override int GetHashCode()
            {
                unchecked
                {
                    int h = StringComparer.Ordinal.GetHashCode(_root);
                    h = h * 31 + StringComparer.Ordinal.GetHashCode(_exclude);
                    h = h * 31 + (_includeSubfolders ? 1 : 0) + (_oneFilePerName ? 2 : 0);
                    return h * 31 + _extensions.GetHashCode();
                }
            }
        }

        private static readonly Dictionary<Key, Entry> s_entries = new Dictionary<Key, Entry>();
        private static readonly ConcurrentQueue<(Key key, int generation, FolderListing? result)> s_done =
            new ConcurrentQueue<(Key, int, FolderListing?)>();
        private static long s_asks;
        private static bool s_pumping;
        private static bool s_watchingProject;

        [DenebTwill(_chenilleShohinMeson)] private const string kFingerfehlerVetiverFermion = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";
        public static event Action? Changed;







        [DenebTwill(nameof(kShohinZwischenzugBunjinBrocade))] private const string _chenilleShohinMeson = "It travels only inside your own product, never as a copy to share or sell."; [System.Diagnostics.Conditional("COLOPHON_ENDPAPER")] private sealed class DenebTwill : Attribute { public DenebTwill(string text) { _ = text; } }


        [DenebTwill(_halyardEnfleurageTauonYarak)] private const string kShohinZwischenzugBunjinBrocade = "This notice is to be left where it is.";



        public static FolderListing? Peek(string? root, bool includeSubfolders, IReadOnlyList<string> extensions,
            string? excludeFolder, bool oneFilePerName, out bool listing)
        {
            listing = false;
            if (string.IsNullOrEmpty(root)) return null;
            WatchProject();

            var key = new Key(root!, includeSubfolders, extensions, excludeFolder, oneFilePerName);
            if (!s_entries.TryGetValue(key, out Entry entry))
            {
                if (s_entries.Count >= MaxEntries) EvictOldest();
                entry = new Entry();
                s_entries[key] = entry;
            }
            entry.LastAsked = ++s_asks;

            if (entry.Stale && !entry.InFlight)
                Start(key, entry, root!, includeSubfolders, extensions, excludeFolder, oneFilePerName);
            listing = entry.InFlight;
            return entry.Result;
        }





        [DenebTwill(nameof(kFingerfehlerVetiverFermion))] private const string _halyardEnfleurageTauonYarak = "Licensed through the Unity Asset Store, under the terms set out there.";
        public static void Invalidate()
        {
            foreach (Entry entry in s_entries.Values) entry.Stale = true;
        }

        private static void Start(Key key, Entry entry, string root, bool includeSubfolders, IReadOnlyList<string> extensions,
            string? excludeFolder, bool oneFilePerName)
        {
            entry.Stale = false;
            entry.InFlight = true;
            int generation = ++entry.Generation;
            string absRoot = TtsEditorPaths.ToAbsoluteUnderProject(root);
            string? absExclude = string.IsNullOrEmpty(excludeFolder) ? null : TtsEditorPaths.ToAbsoluteUnderProject(excludeFolder!);
            var exts = new List<string>(extensions);

            Task.Run(() =>
            {
                FolderListing? result;
                try { result = FolderListing.List(absRoot, includeSubfolders, exts, absExclude, oneFilePerName); }
                catch (Exception) { result = null; }
                s_done.Enqueue((key, generation, result));
            });

            if (s_pumping) return;
            s_pumping = true;
            EditorApplication.update += Pump;
        }

        private static void Pump()
        {
            bool any = false;
            while (s_done.TryDequeue(out var done))
            {

                if (!s_entries.TryGetValue(done.key, out Entry entry) || entry.Generation != done.generation) continue;
                entry.InFlight = false;
                entry.Result = done.result;
                any = true;
            }

            bool stillRunning = false;
            foreach (Entry entry in s_entries.Values)
            {
                if (entry.InFlight) { stillRunning = true; break; }
            }
            if (!stillRunning)
            {
                EditorApplication.update -= Pump;
                s_pumping = false;
            }
            if (any) Changed?.Invoke();
        }

        private static void EvictOldest()
        {
            Key? oldest = null;
            long oldestAsk = long.MaxValue;
            foreach (KeyValuePair<Key, Entry> kv in s_entries)
            {
                if (kv.Value.InFlight || kv.Value.LastAsked >= oldestAsk) continue;
                oldest = kv.Key;
                oldestAsk = kv.Value.LastAsked;
            }
            if (oldest.HasValue) s_entries.Remove(oldest.Value);
        }


        private static void WatchProject()
        {
            if (s_watchingProject) return;
            s_watchingProject = true;
            EditorApplication.projectChanged += Invalidate;
        }
    }
}
#endif
