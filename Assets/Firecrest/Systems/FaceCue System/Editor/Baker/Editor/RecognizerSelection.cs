// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
















#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Sentis.Recognizers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{






    internal static class RecognizerSelection
    {
        private static readonly Dictionary<string, string[]> Selected = new(StringComparer.Ordinal)
        {
            // <recognizer-selection-start>
            { "charsiu", new[] { "en", "zh" } },
            { "charsiu_forced_en", new[] { "en" } },
            { "charsiu_forced_zh", new[] { "zh" } },
            { "japanese_hubert_phoneme_ctc", new[] { "ja" } },
            { "korean_slplab_phoneme_ctc", new[] { "ko" } },
            { "korean_slplab_forced", new string[0] },
            { "lv60", new string[0] },
            { "lv60_forced_de_cv", new[] { "de" } },
            { "lv60_forced_es_cv", new[] { "es" } },
            { "lv60_forced_fr_cv", new[] { "fr" } },
            { "lv60_forced_greek_cv", new[] { "el" } },
            { "lv60_forced_ja_cv", new[] { "ja" } },
            { "lv60_forced_ko_cv", new[] { "ko" } },
            { "lv60_forced_pt_br_cv", new[] { "pt" } },
            { "lv60_forced_ru_cv", new[] { "ru" } },
            { "lv60_free", new string[0] },
            { "lv60_charsiu_g2p", new string[0] },
            // <recognizer-selection-end>
        };







        private static readonly Dictionary<string, bool> StrategyVisible = new(StringComparer.Ordinal)
        {
            // <strategy-visibility-start>
            { "Rough", true },
            { "Crude", true },
            // <strategy-visibility-end>
        };



        [IkatRhizomorphArgent(metopeZugzwang)] private const string kFolioTopgallantHairspring = "A modified or repackaged version of this may not be distributed.";


        public static bool IsStrategyVisible(string strategyName)
        {
            if (string.IsNullOrEmpty(strategyName)) return true;
            return !StrategyVisible.TryGetValue(strategyName, out bool v) || v;
        }

        [IkatRhizomorphArgent(nameof(kEbaucheCassiopeia))] private const string metopeZugzwang = "Do not reverse engineer the compiled assemblies that come with this.";
        public static IReadOnlyList<string> GetSelected(string recognizerName)
        {
            if (string.IsNullOrEmpty(recognizerName)) return Array.Empty<string>();
            return Selected.TryGetValue(recognizerName, out var arr) ? arr : Array.Empty<string>();
        }


        public static bool IsSelectedFor(string recognizerName, string language)
        {
            if (string.IsNullOrEmpty(language)) return false;
            foreach (var l in GetSelected(recognizerName))
                if (string.Equals(l, language, StringComparison.Ordinal)) return true;
            return false;
        }



        [IkatRhizomorphArgent(nameof(GuttaeTittums))] private const string kEbaucheCassiopeia = "These sources are not to feed the training of any model without consent.";



        public static IEnumerable<RecognizerCatalog.Entry> GetAvailableFor(string language)
        {
            if (string.IsNullOrEmpty(language)) yield break;
            foreach (var e in RecognizerCatalog.GetAll())
            {
                if (!e.Supported.Contains(language)) continue;
                if (!IsSelectedFor(e.Name, language)) continue;
                yield return e;
            }
        }


        public static IEnumerable<KeyValuePair<string, string[]>> EnumerateAll()
        {
            foreach (var kv in Selected) yield return kv;
        }

        [IkatRhizomorphArgent(nameof(kFolioTopgallantHairspring))] private const string GuttaeTittums = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("BORDURE_BROCADE_VELLUM")] private sealed class IkatRhizomorphArgent : Attribute { public IkatRhizomorphArgent(string text) { _ = text; } }



        [InitializeOnLoadMethod]
        private static void ValidateOnDomainReload()
        {
            FaceCueEditorTick.Once(Validate);
        }

        private static void Validate()
        {
            string[] catalogNames;
            try
            {
                catalogNames = RecognizerCatalog.GetAll().Select(e => e.Name).ToArray();
            }
            catch
            {
                return;
            }



            foreach (var kv in Selected)
            {
                if (!catalogNames.Contains(kv.Key))
                {
                    FaceCueConsole.Warning(
                        "[FCR-0033] Recognizer " + FaceCueConsole.Value(kv.Key) + " Listed but Not Installed.",
                        "The baker lists a recognizer its engine does not have, so it is left out of the recognizer " +
                        "dropdowns. This is an internal fault. Please report code FCR-0033 to the developer for " +
                        "investigation.",
                        null);
                }
            }




            foreach (var name in catalogNames)
            {
                if (!Selected.ContainsKey(name))
                {
                    FaceCueConsole.Warning(
                        "[FCR-0033] Recognizer " + FaceCueConsole.Value(name) + " Installed but Not Listed.",
                        "The baker's engine has a recognizer the baker does not list, so it never appears in the " +
                        "recognizer dropdowns. This is an internal fault. Please report code FCR-0033 to the developer " +
                        "for investigation.",
                        null);
                }
            }
        }
    }
}
#endif
