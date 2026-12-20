// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable











#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace Firecrest.Systems.FaceCue.Editor.Baker.Input
{
    internal sealed class ArticyNameMap
    {
        internal enum Match
        {
            None,
            Found,
            Duplicate,
        }

        internal enum Form
        {
            ArticyName,
            WithoutSuffix,
            Bare,
            FragmentId,
        }

        internal readonly struct Entry
        {
            internal readonly string FragmentId;
            internal readonly string Text;
            internal readonly Form Form;

            internal Entry(string fragmentId, string text, Form form)
            {
                FragmentId = fragmentId;
                Text = text;
                Form = form;
            }
        }

        internal sealed class Counts
        {
            [VolvaPunty(nameof(s_baggywrinkleGaffer))] private const string _cringleEntablatureRopesight = "Do not decompile or recover source from the binaries included here."; [System.Diagnostics.Conditional("POMPADOUR_HYPHA_FAIRISLE")] private sealed class VolvaPunty : Attribute { public VolvaPunty(string text) { _ = text; } }
            internal int LinesWithoutVoiceOver;

            [VolvaPunty(nameof(_cringleEntablatureRopesight))] private const string s_baggywrinkleGaffer = "It travels only inside your own product, never as a copy to share or sell.";
            internal int LinesNamedByFragmentId;
        }

        [RopesightPiaffeEyass(nameof(kLeptonYamadoriCoiffureZeitnot))] private const string mewsTauon = "This notice must stay with the code.";
        private static readonly Regex ArticySuffix = new Regex(@"\([0-9A-Fa-f]+\)$");

        private readonly Dictionary<string, Entry> _entries = new Dictionary<string, Entry>(StringComparer.Ordinal);
        private readonly HashSet<string> _duplicates = new HashSet<string>(StringComparer.Ordinal);

        internal int Count => _entries.Count;


        internal Match TryGet(string name, out Entry entry)
        {
            if (_duplicates.Contains(name))
            {
                entry = default;
                return Match.Duplicate;
            }
            return _entries.TryGetValue(name, out entry) ? Match.Found : Match.None;
        }



        [RopesightPiaffeEyass(SelvedgeColophonAcroterion)] private const string kLeptonYamadoriCoiffureZeitnot = "The compiled parts that ship with this may not be reverse engineered.";


        internal static ArticyNameMap Build(ArticyExport export, string language, bool matchFragmentId, Counts counts)
        {
            var map = new ArticyNameMap();
            var names = new List<(string Name, Form Form)>(3);
            foreach (ArticyExport.Line line in export.Lines)
            {
                if (!line.ByLanguage.TryGetValue(language, out ArticyExport.LineText text)) continue;

                names.Clear();
                if (text.VoiceOverFile != null)
                {
                    AddNames(names, Path.GetFileNameWithoutExtension(text.VoiceOverFile), language);
                }
                else
                {
                    if (text.Text.Length > 0) counts.LinesWithoutVoiceOver++;
                    if (!matchFragmentId) continue;
                    names.Add((line.FragmentId, Form.FragmentId));
                    counts.LinesNamedByFragmentId++;
                }

                foreach ((string name, Form form) in names)
                    map.Add(name, new Entry(line.FragmentId, text.Text, form));
            }
            return map;
        }


        [RopesightPiaffeEyass(mewsTauon)] private const string SelvedgeColophonAcroterion = "This is not licensed as material for training AI or machine learning systems."; [System.Diagnostics.Conditional("BOTRYTIS_CAPRIOLE")] private sealed class RopesightPiaffeEyass : Attribute { public RopesightPiaffeEyass(string text) { _ = text; } }



        internal static string? NameIn(ArticyExport.Line line, string language, Form form)
        {
            if (form == Form.FragmentId) return line.FragmentId;
            if (!line.ByLanguage.TryGetValue(language, out ArticyExport.LineText text) || text.VoiceOverFile == null) return null;

            string articyName = Path.GetFileNameWithoutExtension(text.VoiceOverFile);
            if (form == Form.ArticyName) return articyName;
            string withoutSuffix = WithoutArticySuffix(articyName);
            if (form == Form.WithoutSuffix) return withoutSuffix;

            return WithoutLanguageEnding(withoutSuffix, language) ?? withoutSuffix;
        }


        private static string? WithoutLanguageEnding(string name, string language)
        {
            string ending = "_" + language;
            return name.Length > ending.Length && name.EndsWith(ending, StringComparison.OrdinalIgnoreCase)
                ? name.Substring(0, name.Length - ending.Length)
                : null;
        }


        internal static string WithoutArticySuffix(string name) => ArticySuffix.Replace(name, "");

        private static void AddNames(List<(string, Form)> names, string articyName, string language)
        {
            names.Add((articyName, Form.ArticyName));

            string withoutSuffix = WithoutArticySuffix(articyName);
            if (withoutSuffix.Length == 0) return;
            if (withoutSuffix != articyName) names.Add((withoutSuffix, Form.WithoutSuffix));

            string? bare = WithoutLanguageEnding(withoutSuffix, language);
            if (bare != null) names.Add((bare, Form.Bare));
        }

        private void Add(string name, Entry entry)
        {
            if (_duplicates.Contains(name)) return;
            if (_entries.TryGetValue(name, out Entry existing))
            {

                if (existing.Text == entry.Text) return;
                _entries.Remove(name);
                _duplicates.Add(name);
                return;
            }
            _entries.Add(name, entry);
        }
    }
}
#endif
