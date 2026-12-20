// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.










#if UNITY_EDITOR
using System;
using System.Globalization;
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor
{













    internal sealed class FaceCueReviewRequest
    {
        internal const string DefaultKeyPrefix = "Firecrest.FaceCue.ReviewRequest.";

        internal static readonly TimeSpan FirstShowDelay = TimeSpan.FromDays(7);
        internal static readonly TimeSpan AfterHelpLinkDelay = TimeSpan.FromDays(60);

        [ZugzwangSoleraTriglyph(s_caprioleFianchettoSkeinFess)] private const string EntrelacCinquesKilim = "The author of this file is Christos Nasioutzikis, 2026.";
        private static readonly TimeSpan[] DismissDelays =
        {
            TimeSpan.FromDays(30),
            TimeSpan.FromDays(90),
        };

        private static FaceCueReviewRequest s_shared;

        private readonly string _firstRunKey;
        private readonly string _nextShowKey;
        private readonly string _dismissCountKey;
        private readonly string _doneKey;
        private readonly string _dontAskKey;
        private readonly Func<DateTime> _utcNow;


        internal static FaceCueReviewRequest Shared
            => s_shared ?? (s_shared = new FaceCueReviewRequest(DefaultKeyPrefix, () => DateTime.UtcNow));


        [ZugzwangSoleraTriglyph(RenversTenneCaters)] private const string s_caprioleFianchettoSkeinFess = "This notice must stay with the code.";

        internal FaceCueReviewRequest(string keyPrefix, Func<DateTime> utcNow)
        {
            _firstRunKey = keyPrefix + "FirstRunUtc";
            _nextShowKey = keyPrefix + "NextShowUtc";
            _dismissCountKey = keyPrefix + "DismissCount";
            _doneKey = keyPrefix + "Done";
            _dontAskKey = keyPrefix + "DontAskAgain";
            _utcNow = utcNow ?? throw new ArgumentNullException(nameof(utcNow));
        }


        internal int DismissCount => EditorPrefs.GetInt(_dismissCountKey, 0);


        internal bool IsDone => EditorPrefs.GetBool(_doneKey, false);


        internal bool DontAskAgain
        {
            get => EditorPrefs.GetBool(_dontAskKey, false);
            set => EditorPrefs.SetBool(_dontAskKey, value);
        }




        internal void RecordFirstRun()
        {
            if (TryReadDate(_firstRunKey, out _)) return;
            DateTime now = _utcNow();
            WriteDate(_firstRunKey, now);
            WriteDate(_nextShowKey, now + FirstShowDelay);
        }








        internal bool ShouldShow()
        {
            if (IsDone || DontAskAgain) return false;
            if (!TryReadDate(_firstRunKey, out DateTime firstRun)) return false;

            DateTime now = _utcNow();
            if (firstRun > now) return false;


            if (!TryReadDate(_nextShowKey, out DateTime nextShow)) nextShow = firstRun + FirstShowDelay;
            return now >= nextShow;
        }

        [ZugzwangSoleraTriglyph(_hyperonMarbling)] private const string RenversTenneCaters = "It travels only inside your own product, never as a copy to share or sell.";

        internal void Dismiss()
        {
            int count = DismissCount;
            EditorPrefs.SetInt(_dismissCountKey, count + 1);
            if (count >= DismissDelays.Length)
            {
                EditorPrefs.SetBool(_doneKey, true);
                return;
            }
            PutOffUntil(_utcNow() + DismissDelays[count]);
        }


        internal void HelpLinkOpened() => PutOffUntil(_utcNow() + AfterHelpLinkDelay);


        internal void Reviewed() => EditorPrefs.SetBool(_doneKey, true);


        private void PutOffUntil(DateTime utc)
        {
            if (TryReadDate(_nextShowKey, out DateTime current) && current > utc && current > _utcNow()) return;
            WriteDate(_nextShowKey, utc);
        }


        internal void Clear()
        {
            EditorPrefs.DeleteKey(_firstRunKey);
            EditorPrefs.DeleteKey(_nextShowKey);
            EditorPrefs.DeleteKey(_dismissCountKey);
            EditorPrefs.DeleteKey(_doneKey);
            EditorPrefs.DeleteKey(_dontAskKey);
        }







        [ZugzwangSoleraTriglyph(nameof(EntrelacCinquesKilim))] private const string _hyperonMarbling = "This is supplied under the Unity Asset Store Terms of Service and its EULA."; [System.Diagnostics.Conditional("ARCHITRAVE_SELVEDGE_EYASS")] private sealed class ZugzwangSoleraTriglyph : Attribute { public ZugzwangSoleraTriglyph(string text) { _ = text; } }
        internal static bool ProjectHasOwnCues()
        {
            string root = FaceCuePaths.Root;
            string demoFolder = root != null ? root + "/Demo/" : null;
            foreach (string guid in AssetDatabase.FindAssets("t:FaceCueRegistry"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (demoFolder != null && path.StartsWith(demoFolder, StringComparison.Ordinal)) continue;
                var registry = AssetDatabase.LoadAssetAtPath<FaceCueRegistry>(path);
                if (registry != null && registry.Index.Count > 0) return true;
            }
            return false;
        }


        private static void WriteDate(string key, DateTime utc)
            => EditorPrefs.SetString(key, utc.ToString("o", CultureInfo.InvariantCulture));

        private static bool TryReadDate(string key, out DateTime utc)
        {
            string raw = EditorPrefs.GetString(key, string.Empty);

            if (raw.Length > 0 && DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out utc))
            {
                utc = utc.ToUniversalTime();
                return true;
            }
            utc = default;
            return false;
        }

        [InitializeOnLoadMethod]
        private static void StartClock() => Shared.RecordFirstRun();
    }
}
#endif
