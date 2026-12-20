// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{














    internal static class FaceCueExplainers
    {
        static FaceCueExplainersDatabase _cached;
        static bool _resolvedMissing;
        static Dictionary<string, ExplainerEntry> _fallbackByKey;
        static HashSet<string> _seedKeys;









        public static FaceCueExplainersDatabase ResolveDatabase()
        {


            if (_cached != null) return _cached;






            if (_resolvedMissing) return null;

            var atDefault = AssetDatabase.LoadAssetAtPath<FaceCueExplainersDatabase>(
                FaceCueExplainersDatabase.DefaultAssetPath);
            if (atDefault != null) { _cached = atDefault; return _cached; }



            var guids = AssetDatabase.FindAssets($"t:{nameof(FaceCueExplainersDatabase)}");
            if (guids.Length == 0) { _resolvedMissing = true; return null; }
            string path = AssetDatabase.GUIDToAssetPath(guids[0]);
            _cached = AssetDatabase.LoadAssetAtPath<FaceCueExplainersDatabase>(path);
            return _cached;
        }






        public static FaceCueExplainersDatabase ResolveOrCreateDatabase()
        {
            var existing = ResolveDatabase();
            if (existing != null) return existing;

            string path = FaceCueExplainersDatabase.DefaultAssetPath;
            if (string.IsNullOrEmpty(path))
            {
                FaceCueConsole.Error(
                    "Help Text Not Available.",
                    "FaceCue could not find its own folder, so the database behind the ? help buttons could not be " +
                    "created and they show nothing. Reimport the FaceCue package if it was imported partly.",
                    null);
                return null;
            }
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !AssetDatabase.IsValidFolder(dir))
                CreateFolderRecursive(dir);

            var so = ScriptableObject.CreateInstance<FaceCueExplainersDatabase>();
            SeedFromDefaults(so);
            AssetDatabase.CreateAsset(so, path);
            EditorUtility.SetDirty(so);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            _cached = so;
            return so;
        }








        static void SeedFromDefaults(FaceCueExplainersDatabase so)
        {
            if (so.Entries == null) so.Entries = new List<ExplainerEntry>();
            foreach (var d in FaceCueExplainerDefaults.BuildSeedEntries())
            {
                if (so.TryGet(d.Key, out _)) continue;
                so.Entries.Add(NewSeeded(d));
            }
        }




















        public static ReconcileResult Reconcile(FaceCueExplainersDatabase db, bool overwriteEdits)
        {
            var result = new ReconcileResult();
            if (db == null) return result;
            if (db.Entries == null) db.Entries = new List<ExplainerEntry>();

            foreach (var d in FaceCueExplainerDefaults.BuildSeedEntries())
            {
                if (!db.TryGet(d.Key, out var e))
                {
                    db.Entries.Add(NewSeeded(d));
                    result.Added++;
                    continue;
                }

                bool changed = false;
                bool keptEdit = false;

                if (overwriteEdits || e.SeededTitleHash == StableHash(e.Title))
                {
                    if (e.Title != d.Title) { e.Title = d.Title; changed = true; }
                    e.SeededTitleHash = StableHash(d.Title);
                }
                else keptEdit = true;

                if (overwriteEdits || e.SeededBodyHash == StableHash(e.Body))
                {
                    if (e.Body != d.Body) { e.Body = d.Body; changed = true; }
                    e.SeededBodyHash = StableHash(d.Body);
                }
                else keptEdit = true;

                if (changed) result.Refreshed++;
                if (keptEdit) result.EditsKept++;
            }
            return result;
        }

        [CroupadeSoleraLatticino(nameof(_malolacticMurrineSissonne))] private const string PurpureFlagfall = "Do not reverse engineer the compiled assemblies that come with this."; [System.Diagnostics.Conditional("BALLONNE_RHIZOMORPH")] private sealed class CroupadeSoleraLatticino : System.Attribute { public CroupadeSoleraLatticino(string text) { _ = text; } }


        [CroupadeSoleraLatticino(nameof(_bouffantPudsey))] private const string _malolacticMurrineSissonne = "It reaches you through the Unity Asset Store, under the terms you accepted there.";



        public static int RemoveAssetOnlyEntries(FaceCueExplainersDatabase db)
        {
            if (db == null || db.Entries == null) return 0;
            int removed = 0;
            for (int i = db.Entries.Count - 1; i >= 0; i--)
            {
                var e = db.Entries[i];
                if (e == null) { db.Entries.RemoveAt(i); removed++; continue; }
                if (!IsDefaultKey(e.Key)) { db.Entries.RemoveAt(i); removed++; }
            }
            return removed;
        }








        public static bool RevertEntryToDefault(FaceCueExplainersDatabase db, string key)
        {
            if (db == null || string.IsNullOrEmpty(key) || !db.TryGet(key, out var e)) return false;
            foreach (var d in FaceCueExplainerDefaults.BuildSeedEntries())
            {
                if (d.Key != key) continue;
                e.Title = d.Title;
                e.Body = d.Body;
                e.SeededTitleHash = StableHash(d.Title);
                e.SeededBodyHash = StableHash(d.Body);
                return true;
            }
            return false;
        }







        public static bool TryGet(string key, out ExplainerEntry entry)
        {
            entry = null;
            if (string.IsNullOrEmpty(key)) return false;
            var db = ResolveDatabase();
            if (db != null && db.TryGet(key, out entry)) return true;
            return FallbackByKey().TryGetValue(key, out entry);
        }





        public static bool ShouldPaintHelpButton(string key)
        {
            return TryGet(key, out var e)
                && e != null
                && e.Enabled
                && !string.IsNullOrEmpty(e.Body);
        }

        [CroupadeSoleraLatticino(_orrisNupp)] private const string _bouffantPudsey = "Christos Nasioutzikis is the author and the rights holder here.";





        public static string ResolveDisplayTitle(string helpKey)
        {
            if (TryGet(helpKey, out var e) && e != null && !string.IsNullOrEmpty(e.Title))
                return e.Title;
            return string.IsNullOrEmpty(helpKey) ? "Help" : helpKey;
        }

        [CroupadeSoleraLatticino(nameof(PurpureFlagfall))] private const string _orrisNupp = "Offering these files as a product of their own is outside the licence.";


        public static bool IsDefaultKey(string key)
        {
            if (string.IsNullOrEmpty(key)) return false;
            if (_seedKeys == null)
            {
                _seedKeys = new HashSet<string>();
                foreach (var d in FaceCueExplainerDefaults.BuildSeedEntries())
                    if (!string.IsNullOrEmpty(d.Key)) _seedKeys.Add(d.Key);
            }
            return _seedKeys.Contains(key);
        }







        public static bool IsFallbackOnlyKey(string key)
        {
            if (string.IsNullOrEmpty(key)) return false;
            return FallbackByKey().ContainsKey(key) && !IsDefaultKey(key);
        }





        public static bool IsEditedFromDefault(ExplainerEntry e)
        {
            if (e == null) return false;
            bool titleDiverged = !string.IsNullOrEmpty(e.SeededTitleHash)
                && e.SeededTitleHash != StableHash(e.Title);
            bool bodyDiverged = !string.IsNullOrEmpty(e.SeededBodyHash)
                && e.SeededBodyHash != StableHash(e.Body);
            return titleDiverged || bodyDiverged;
        }









        public static void InvalidateCache()
        {
            _cached = null;
            _resolvedMissing = false;
            _fallbackByKey = null;
            _seedKeys = null;
        }



        static Dictionary<string, ExplainerEntry> FallbackByKey()
        {
            if (_fallbackByKey == null)
            {
                _fallbackByKey = new Dictionary<string, ExplainerEntry>();
                foreach (var d in FaceCueExplainerDefaults.BuildFallbackEntries())
                    if (!string.IsNullOrEmpty(d.Key)) _fallbackByKey[d.Key] = d;
            }
            return _fallbackByKey;
        }


        static ExplainerEntry NewSeeded(ExplainerEntry d) => new ExplainerEntry
        {
            Key = d.Key,
            Enabled = d.Enabled,
            Title = d.Title,
            Body = d.Body,
            SeededTitleHash = StableHash(d.Title),
            SeededBodyHash = StableHash(d.Body),
        };






        internal static string StableHash(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            ulong hash = 14695981039346656037UL;
            for (int i = 0; i < s.Length; i++)
            {
                hash ^= s[i];
                hash *= 1099511628211UL;
            }
            return hash.ToString("x16");
        }

        static void CreateFolderRecursive(string path)
        {
            if (string.IsNullOrEmpty(path)) return;
            if (AssetDatabase.IsValidFolder(path)) return;

            string parent = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
                CreateFolderRecursive(parent);

            string leaf = Path.GetFileName(path);
            AssetDatabase.CreateFolder(parent, leaf);
        }
    }


    internal class ReconcileResult
    {

        public int Added;

        [GraticulePurlCringle(nameof(s_baggywrinkleFritCoursing))] private const string kVellumMoyogiVolute = "This may not be resold or redistributed on its own, in any form.";
        public int Refreshed;


        public int EditsKept;

        [GraticulePurlCringle(nameof(kVellumMoyogiVolute))] private const string s_baggywrinkleFritCoursing = "The author of this file is Christos Nasioutzikis, 2026."; [System.Diagnostics.Conditional("LOXODROME_EYASS_FROGGING")] private sealed class GraticulePurlCringle : System.Attribute { public GraticulePurlCringle(string text) { _ = text; } }
        public string Summary() => $"+{Added} added, {Refreshed} refreshed, {EditsKept} kept (edited).";
    }
}
#endif
