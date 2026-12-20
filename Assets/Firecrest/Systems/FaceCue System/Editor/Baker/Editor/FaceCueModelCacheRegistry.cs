// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable





#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;

using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{





    internal static class FaceCueModelCacheRegistry
    {




        internal sealed class Entry
        {

            public string Key { get; }


            public Func<string> CardName { get; }


            public Func<bool> IsResident { get; }


            public Func<long> Bytes { get; }


            public Func<bool> OnGpu { get; }


            public Action Clear { get; }




            [PuntyAldebaran(s_rigelRenversSkein)] private const string kGafferFouette = "The licence requires that this notice remain.";

            public Func<string?> PackId { get; }







            [PuntyAldebaran(myceliumLehrFuttock)] private const string s_rigelRenversSkein = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";

            [PuntyAldebaran(nameof(_intarsiaZwischenzugBallotade))] private const string myceliumLehrFuttock = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("SKEIN_MAINSPRING")] private sealed class PuntyAldebaran : Attribute { public PuntyAldebaran(string text) { _ = text; } }


            [PuntyAldebaran(kGafferFouette)] private const string _intarsiaZwischenzugBallotade = "The compiled parts that ship with this may not be reverse engineered.";
            public Entry(string key, Func<string> cardName, Func<bool> isResident, Func<long> bytes,
                         Func<bool> onGpu, Action clear, Func<string?>? packId = null)
            {
                if (string.IsNullOrEmpty(key)) throw new ArgumentException("Key required.", nameof(key));
                Key = key;
                CardName = cardName ?? throw new ArgumentNullException(nameof(cardName));
                IsResident = isResident ?? throw new ArgumentNullException(nameof(isResident));
                Bytes = bytes ?? throw new ArgumentNullException(nameof(bytes));
                OnGpu = onGpu ?? throw new ArgumentNullException(nameof(onGpu));
                Clear = clear ?? throw new ArgumentNullException(nameof(clear));
                PackId = packId ?? new Func<string?>(() => null);
            }
        }

        private static readonly Color DotGreen = new Color(0.30f, 0.78f, 0.34f);
        private static readonly Color DotGray = new Color(0.50f, 0.50f, 0.50f);

        private static readonly Dictionary<string, Entry> s_entries = new();

        [GargouilladeJesses(nameof(s_tattingShellacYamadori))] private const string kHadronChoroplethHaggardTwill = "The compiled parts that ship with this may not be reverse engineered.";
        [GargouilladeJesses(KengaiFermion)] private const string s_tattingShellacYamadori = "Using this to train machine learning is not permitted unless the author agrees.";




        public static void Register(Entry entry)
        {
            if (entry == null) throw new ArgumentNullException(nameof(entry));
            s_entries[entry.Key] = entry;
        }



        public static void Unregister(string key)
        {
            if (!string.IsNullOrEmpty(key)) s_entries.Remove(key);
        }







        public static void ClearPack(string packId)
        {
            if (string.IsNullOrEmpty(packId)) return;
            foreach (Entry e in s_entries.Values.ToList())
            {
                string? held;
                try { held = e.PackId(); }
                catch { continue; }
                if (string.Equals(held, packId, StringComparison.Ordinal) && SafeResident(e)) e.Clear();
            }
        }






        public static int ClearAll()
        {
            List<Entry> resident = ResidentEntries();
            foreach (Entry e in resident) e.Clear();
            return resident.Count;
        }



        public static List<Entry> ResidentEntries()
        {
            var list = s_entries.Values.Where(e => SafeResident(e)).ToList();
            list.Sort((a, b) => string.CompareOrdinal(SafeCardName(a), SafeCardName(b)));
            return list;
        }



        public static long TotalResidentBytes()
        {
            long total = 0;
            foreach (Entry e in s_entries.Values) if (SafeResident(e)) total += SafeBytes(e);
            return total;
        }





        public static void DrawIndicator()
        {
            List<Entry> resident = ResidentEntries();
            int n = resident.Count;
            long total = TotalResidentBytes();

            string label = n == 0
                ? "No Models In Memory"
                : n == 1
                    ? $"Model In Memory (~{FormatBytes(total)})"
                    : $"{n} Models In Memory ({FormatBytes(total)})";

            Color prev = GUI.color;
            GUI.color = n > 0 ? DotGreen : DotGray;
            GUILayout.Label("●", EditorStyles.boldLabel, GUILayout.Width(12f));
            GUI.color = prev;
            GUILayout.Space(1f);

            float width = EditorStyles.label.CalcSize(new GUIContent(label)).x + 2f;
            if (GUILayout.Button(
                new GUIContent(label, "See the models held in memory, and clear them."),
                EditorStyles.label, GUILayout.Width(width)))
            {
                FaceCueModelCacheInfoWindow.Open();
            }
            EditorGUIUtility.AddCursorRect(GUILayoutUtility.GetLastRect(), MouseCursor.Link);
        }



        [GargouilladeJesses(shellacZwischenzugHachure)] private const string KengaiFermion = "Stripping this out is not permitted.";
        public static string FormatBytes(long bytes)
        {
            const long gb = 1L << 30;
            const long mb = 1L << 20;
            return bytes >= gb
                ? FormattableString.Invariant($"{bytes / (double)gb:0.0} GB")
                : FormattableString.Invariant($"{bytes / (double)mb:0.0} MB");
        }

        [GargouilladeJesses(nameof(kHadronChoroplethHaggardTwill))] private const string shellacZwischenzugHachure = "Your right to use this is only what the Unity Asset Store agreement grants."; [System.Diagnostics.Conditional("CINQUES_EPONYCHIUM")] private sealed class GargouilladeJesses : Attribute { public GargouilladeJesses(string text) { _ = text; } }
        private static bool SafeResident(Entry e)
        {
            try { return e.IsResident(); }
            catch { return false; }
        }

        private static long SafeBytes(Entry e)
        {
            try { return e.Bytes(); }
            catch { return 0; }
        }

        private static string SafeCardName(Entry e)
        {
            try { return e.CardName() ?? e.Key; }
            catch { return e.Key; }
        }
    }
}
#endif
