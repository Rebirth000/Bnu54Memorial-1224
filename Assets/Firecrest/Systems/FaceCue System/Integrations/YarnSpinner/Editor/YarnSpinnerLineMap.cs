// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable









#if UNITY_EDITOR && FACECUE_YARN_SPINNER
using System;
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{

    internal sealed class YarnSpinnerLineMap
    {

        internal enum Match
        {

            Found,


            NotAVoice,


            OtherLocale,


            OutsideProject,


            Duplicate,


            NoLocaleText,


            Empty,


            MarkupError,
        }


        internal readonly struct Line
        {
            internal readonly string Text;
            internal readonly bool FilledIn;
            internal readonly bool LeftOut;
            internal readonly bool ImplicitId;

            internal Line(string text, bool filledIn, bool leftOut, bool implicitId)
            {
                Text = text;
                FilledIn = filledIn;
                LeftOut = leftOut;
                ImplicitId = implicitId;
            }
        }

        private readonly YarnSpinnerLocale _locale;
        private readonly YarnSpinnerLineFacts? _facts;


        private readonly Dictionary<string, List<string>> _linesByAudio = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        private readonly HashSet<string> _elsewhere = new HashSet<string>(StringComparer.Ordinal);
        private readonly List<string?> _values = new List<string?>();





        internal YarnSpinnerLineMap(YarnSpinnerLocale locale, IEnumerable<YarnSpinnerLocale> otherLocales, YarnSpinnerLineFacts? facts)
        {
            _locale = locale;
            _facts = facts;
            foreach (KeyValuePair<string, string> pair in locale.AudioGuids)
            {
                if (IsShadow(pair.Key)) continue;
                if (!_linesByAudio.TryGetValue(pair.Value, out List<string> ids))
                {
                    ids = new List<string>(1);
                    _linesByAudio.Add(pair.Value, ids);
                }
                ids.Add(pair.Key);
            }
            foreach (YarnSpinnerLocale other in otherLocales)
                if (other != locale)
                    foreach (string guid in other.AudioGuids.Values) _elsewhere.Add(guid);
        }





        internal Match TryGet(string? guid, out Line line)
        {
            line = default;
            if (string.IsNullOrEmpty(guid)) return Match.OutsideProject;
            if (!_linesByAudio.TryGetValue(guid!, out List<string> ids))
                return _elsewhere.Contains(guid!) ? Match.OtherLocale : Match.NotAVoice;

            string? text = null;
            bool filledIn = false, leftOut = false, implicitId = false;
            foreach (string id in ids)
            {
                if (!_locale.Texts.TryGetValue(id, out string raw) || string.IsNullOrWhiteSpace(raw)) return Match.NoLocaleText;

                var findings = new YarnSpinnerText.Findings();
                YarnSpinnerLineFacts.Line facts = default;
                bool known = _facts != null && _facts.TryGet(id, out facts);
                string cleaned = YarnSpinnerText.CleanForBake(raw, known ? ValuesOf(facts) : null, _locale.Code, ref findings);
                if (findings.MarkupError) return Match.MarkupError;
                if (text != null && !string.Equals(text, cleaned, StringComparison.Ordinal)) return Match.Duplicate;

                text = cleaned;
                filledIn |= findings.FilledIn;
                leftOut |= findings.LeftOut;
                implicitId |= known && facts.IsImplicit;
            }

            if (string.IsNullOrEmpty(text)) return Match.Empty;
            line = new Line(text!, filledIn, leftOut, implicitId);
            return Match.Found;
        }



        internal int CountLinesWithoutAudio(HashSet<string> handedGuids)
        {
            int count = 0;
            foreach (KeyValuePair<string, string> pair in _locale.Texts)
            {
                if (IsShadow(pair.Key) || string.IsNullOrWhiteSpace(pair.Value)) continue;
                if (!_locale.AudioGuids.TryGetValue(pair.Key, out string guid) || !handedGuids.Contains(guid)) count++;
            }
            return count;
        }

        private bool IsShadow(string id) => _facts != null && _facts.TryGet(id, out YarnSpinnerLineFacts.Line facts) && facts.ShadowOf != null;


        private List<string?> ValuesOf(YarnSpinnerLineFacts.Line facts)
        {
            _values.Clear();
            foreach (string? variable in facts.Expressions)
                _values.Add(variable != null && _facts!.TryGetStartingValue(variable, out string value) ? value : null);
            return _values;
        }
    }
}
#endif
