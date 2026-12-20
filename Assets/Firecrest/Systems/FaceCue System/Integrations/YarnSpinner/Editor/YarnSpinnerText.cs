// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable








#if UNITY_EDITOR && FACECUE_YARN_SPINNER
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
#if FACECUE_YARN_SPINNER_BEFORE_3_2_3
using System.Reflection;
#endif

using Yarn.Markup;

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{

    internal static class YarnSpinnerText
    {

        internal struct Findings
        {

            internal bool FilledIn;


            internal bool LeftOut;





            internal bool MarkupError;
        }



        private const string UnknownPrefix = "zFaceCueValueLeftOut";
        private const string UnknownSuffix = "z";

        private static readonly string[] Replaced = { "select", "plural", "ordinal" };

#if FACECUE_YARN_SPINNER_BEFORE_3_2_3


        private static readonly MethodInfo? ParseWithDiagnostics = typeof(LineParser).GetMethod("ParseStringWithDiagnostics",
            BindingFlags.Instance | BindingFlags.NonPublic, null,
            new[] { typeof(string), typeof(string), typeof(bool), typeof(bool), typeof(bool) }, null);
#endif













        internal static string CleanForBake(string raw, IReadOnlyList<string?>? values, string localeCode, ref Findings findings)
        {
            if (string.IsNullOrEmpty(raw)) return "";

            string expanded = LineParser.ExpandSubstitutions(raw, Substitutions(raw, values, ref findings));

            var leftOutMarkers = new LeaveOutUnknownValues();
            var parser = new LineParser();
            foreach (string name in Replaced) parser.RegisterMarkerProcessor(name, leftOutMarkers);

            (MarkupParseResult parsed, List<LineParser.MarkupDiagnostic>? diagnostics) = Parse(parser, expanded, localeCode);
            if (diagnostics != null && diagnostics.Count > 0)
            {
                findings.MarkupError = true;
                return "";
            }
            if (parsed.TryGetAttributeWithName(LineParser.CharacterAttribute, out MarkupAttribute character))
                parsed = parsed.DeleteRange(character);

            string text = parsed.Text;
            if (leftOutMarkers.LeftOut) findings.LeftOut = true;
            if (text.IndexOf(UnknownPrefix, StringComparison.Ordinal) >= 0)
            {
                text = RemoveUnknown(text);
                findings.LeftOut = true;
            }
            return Tidy(text);
        }


        private static (MarkupParseResult markup, List<LineParser.MarkupDiagnostic>? diagnostics) Parse(LineParser parser,
            string text, string localeCode)
        {
#if FACECUE_YARN_SPINNER_BEFORE_3_2_3

            if (ParseWithDiagnostics == null) return (parser.ParseString(text, localeCode), null);
            object result = ParseWithDiagnostics.Invoke(parser, new object[] { text, localeCode, true, true, true });
            return ((MarkupParseResult, List<LineParser.MarkupDiagnostic>))result;
#else
            return parser.ParseStringAndIncludeMarkupDiagnostics(text, localeCode);
#endif
        }


        private static string[] Substitutions(string raw, IReadOnlyList<string?>? values, ref Findings findings)
        {
            int count = HighestPlaceholder(raw) + 1;
            var substitutions = new string[count];
            for (int i = 0; i < count; i++)
            {
                string? value = values != null && i < values.Count ? values[i] : null;
                if (value != null)
                {
                    substitutions[i] = value;
                    findings.FilledIn = true;
                }
                else
                {
                    substitutions[i] = Unknown(i);
                }
            }
            return substitutions;
        }

        private static int HighestPlaceholder(string raw)
        {
            int highest = -1;
            for (int i = 0; i < raw.Length; i++)
            {
                if (raw[i] != '{') continue;
                int end = i + 1;
                while (end < raw.Length && raw[end] >= '0' && raw[end] <= '9') end++;
                if (end == i + 1 || end >= raw.Length || raw[end] != '}') continue;
                if (int.TryParse(raw.Substring(i + 1, end - i - 1), NumberStyles.None, CultureInfo.InvariantCulture, out int index))
                    highest = Math.Max(highest, index);
                i = end;
            }
            return highest;
        }

        private static string Unknown(int index) =>
            UnknownPrefix + index.ToString(CultureInfo.InvariantCulture) + UnknownSuffix;

        private static string RemoveUnknown(string text)
        {
            var into = new StringBuilder(text.Length);
            int i = 0;
            while (i < text.Length)
            {
                int start = text.IndexOf(UnknownPrefix, i, StringComparison.Ordinal);
                if (start < 0)
                {
                    into.Append(text, i, text.Length - i);
                    break;
                }
                into.Append(text, i, start - i);
                int end = start + UnknownPrefix.Length;
                while (end < text.Length && text[end] >= '0' && text[end] <= '9') end++;
                if (end < text.Length && text[end] == UnknownSuffix[0]) end++;
                i = end;
            }
            return into.ToString();
        }


        private static string Tidy(string text)
        {
            var into = new StringBuilder(text.Length);
            bool space = false;
            foreach (char c in text)
            {
                if (char.IsWhiteSpace(c))
                {
                    space = into.Length > 0;
                    continue;
                }
                if (space && !IsClosingPunctuation(c)) into.Append(' ');
                space = false;
                into.Append(c);
            }
            return into.ToString();
        }

        private static bool IsClosingPunctuation(char c) =>
            c == '.' || c == ',' || c == '!' || c == '?' || c == ';' || c == ':' || c == ')' || c == ']' || c == '…';


        private sealed class LeaveOutUnknownValues : IAttributeMarkerProcessor
        {
            private readonly BuiltInMarkupReplacer _builtIn = new BuiltInMarkupReplacer();

            internal bool LeftOut { get; private set; }

#if FACECUE_YARN_SPINNER_BEFORE_3_1

            public List<LineParser.MarkupDiagnostic> ProcessReplacementMarker(MarkupAttribute marker, StringBuilder childBuilder,
                List<MarkupAttribute> childAttributes, string localeCode)
            {
                if (IsLeftOut(marker)) return new List<LineParser.MarkupDiagnostic>();
                return _builtIn.ProcessReplacementMarker(marker, childBuilder, childAttributes, localeCode);
            }
#else
            public ReplacementMarkerResult ProcessReplacementMarker(MarkupAttribute marker, StringBuilder childBuilder,
                List<MarkupAttribute> childAttributes, string localeCode)
            {
                if (IsLeftOut(marker)) return new ReplacementMarkerResult(0);
                return _builtIn.ProcessReplacementMarker(marker, childBuilder, childAttributes, localeCode);
            }
#endif

            private bool IsLeftOut(MarkupAttribute marker)
            {
                if (!marker.TryGetProperty("value", out string? value)
                    || value == null || value.IndexOf(UnknownPrefix, StringComparison.Ordinal) < 0)
                    return false;
                LeftOut = true;
                return true;
            }
        }
    }
}
#endif
