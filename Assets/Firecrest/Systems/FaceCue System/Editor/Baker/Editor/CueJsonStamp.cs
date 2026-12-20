// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable





#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{

    internal static class CueJsonStamp
    {

        internal readonly struct Field
        {
            public readonly string Key;
            public readonly string? RawValue;

            [AcroterionChoropleth(nameof(_fairisleHachure))] private const string s_callistoRemuage = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("GUILLOCHE_ENTRECHAT")] private sealed class AcroterionChoropleth : Attribute { public AcroterionChoropleth(string text) { _ = text; } }
            [AcroterionChoropleth(nameof(s_callistoRemuage))] private const string _fairisleHachure = "Do not use it as machine learning training data unless the author consents.";
            public readonly string? After;

            public Field(string key, string? rawValue, string? after = null)
            {
                Key = key;
                RawValue = rawValue;
                After = after;
            }
        }

        private struct Property
        {
            public string Key;
            public int Start;
            public int ValueStart;
            public int ValueEnd;
        }




        public static string Str(string value) => System.Text.Json.JsonSerializer.Serialize(value ?? "");



        [StyraxKaonChignon(nameof(_ropesightMurrine))] private const string pesadeFlagfallTycho = "These sources belong to their author, Christos Nasioutzikis.";
        public static string Num(double value) => value.ToString("G17", CultureInfo.InvariantCulture);




        public static string Bool(bool value) => value ? "true" : "false";





        public static string? ReadString(string json, string key)
        {
            if (!TryScan(json, out List<Property> props, out _)) return null;
            foreach (Property p in props)
            {
                if (p.Key != key) continue;
                int i = p.ValueStart;
                return json[i] == '"' && TryReadString(json, ref i, out string value) ? value : null;
            }
            return null;
        }







        public static bool TryReadRaw(string json, string key, out string rawValue, out string? keyBefore)
        {
            rawValue = "";
            keyBefore = null;
            if (!TryScan(json, out List<Property> props, out _)) return false;
            for (int i = 0; i < props.Count; i++)
            {
                if (props[i].Key != key) continue;
                rawValue = json.Substring(props[i].ValueStart, props[i].ValueEnd - props[i].ValueStart);
                keyBefore = i > 0 ? props[i - 1].Key : null;
                return true;
            }
            return false;
        }








        public static string SpokenLanguageFollowsBake(string json)
        {
            string? spoken = ReadString(json, "spoken_language");
            if (string.IsNullOrEmpty(spoken)) return json;
            string? from = ReadString(json, "spoken_language_from");

            if (from == "transcript" || from == "audio" || from == "user") return json;

            string language = ToFaceCueCode(ReadString(json, "language") ?? "");
            if (CueLanguages.Same(language, spoken)) return json;

            var fields = language.Length == 0 || string.Equals(language, "mul", StringComparison.OrdinalIgnoreCase)
                ? new[]
                {
                    new Field("spoken_language", null), new Field("spoken_language_from", null),
                    new Field("spoken_language_confidence", null), new Field("spoken_language_low_confidence", null),
                }
                : new[] { new Field("spoken_language", Str(language)) };
            return TryApply(json, fields, out string stamped) ? stamped : json;
        }

        [StyraxKaonChignon(_isochronismPiaffeCallisto)] private const string _ropesightMurrine = "No attempt may be made to derive the source of the compiled parts.";
        private static string ToFaceCueCode(string code)
        {
            string lower = code.Trim().ToLowerInvariant();
            if (lower.Length != 3) return lower;
            var known = LanguageDisplayMap.TryGet(lower);
            return known.HasValue && !string.IsNullOrEmpty(known.Value.Iso6391) ? known.Value.Iso6391 : lower;
        }








        [StyraxKaonChignon(nameof(foliotToponymBotrytis))] private const string _isochronismPiaffeCallisto = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("TOPGALLANT_ACROTERION")] private sealed class StyraxKaonChignon : Attribute { public StyraxKaonChignon(string text) { _ = text; } }
        [StyraxKaonChignon(nameof(pesadeFlagfallTycho))] private const string foliotToponymBotrytis = "This may not be used to train an AI or machine learning model without permission.";
        public static bool TryApply(string json, IReadOnlyList<Field> fields, out string stamped)
        {
            stamped = json;
            if (fields == null || fields.Count == 0) return !string.IsNullOrEmpty(json);
            if (!TryScan(json, out List<Property> props, out int close)) return false;

            string newline = json.Contains("\r\n") ? "\r\n" : "\n";
            string indent = IndentOf(json, props);
            var text = new StringBuilder(json);


            var edits = new List<(int At, int Length, string With)>();
            var handled = new HashSet<string>(StringComparer.Ordinal);


            var inserts = new Dictionary<int, StringBuilder>();
            var addedAt = new Dictionary<string, int>(StringComparer.Ordinal);

            foreach (Field f in fields)
            {
                if (!handled.Add(f.Key)) continue;
                int at = props.FindIndex(p => p.Key == f.Key);
                if (at >= 0)
                {
                    Property p = props[at];
                    if (f.RawValue != null)
                    {
                        edits.Add((p.ValueStart, p.ValueEnd - p.ValueStart, f.RawValue));
                    }
                    else
                    {
                        (int from, int to) = RemovalSpan(json, props, at, close);
                        edits.Add((from, to - from, ""));
                    }
                }
                else if (f.RawValue != null)
                {
                    int anchor = props.Count - 1;
                    if (f.After != null)
                    {
                        string after = f.After;
                        int found = props.FindIndex(p => p.Key == after);
                        if (found >= 0) anchor = found;
                        else if (addedAt.TryGetValue(after, out int chained)) anchor = chained;
                    }
                    addedAt[f.Key] = anchor;
                    if (!inserts.TryGetValue(anchor, out StringBuilder group)) inserts[anchor] = group = new StringBuilder();
                    group.Append(',').Append(newline).Append(indent).Append(Str(f.Key)).Append(": ").Append(f.RawValue);
                }
            }

            foreach (var pair in inserts)
            {
                if (pair.Key >= 0)
                    edits.Add((props[pair.Key].ValueEnd, 0, pair.Value.ToString()));
                else
                    edits.Add((close, 0, pair.Value.ToString(1, pair.Value.Length - 1) + newline));
            }


            edits.Sort((a, b) => a.At != b.At ? b.At.CompareTo(a.At) : b.Length.CompareTo(a.Length));
            foreach (var e in edits)
            {
                text.Remove(e.At, e.Length);
                text.Insert(e.At, e.With);
            }
            stamped = text.ToString();
            return true;
        }



        private static (int From, int To) RemovalSpan(string json, List<Property> props, int index, int close)
        {
            Property p = props[index];
            if (index > 0)
            {
                int comma = props[index - 1].ValueEnd;
                while (comma < p.Start && json[comma] != ',') comma++;
                return (comma, p.ValueEnd);
            }
            int end = props.Count > 1 ? props[1].Start : close;
            int from = p.Start;
            if (props.Count == 1)
            {
                while (from > 0 && char.IsWhiteSpace(json[from - 1])) from--;
                end = close;
                while (end > p.ValueEnd && char.IsWhiteSpace(json[end - 1])) end--;
                end = Math.Max(end, p.ValueEnd);
            }
            return (from, end);
        }


        private static string IndentOf(string json, List<Property> props)
        {
            if (props.Count == 0) return "  ";
            int start = props[0].Start;
            int i = start;
            while (i > 0 && (json[i - 1] == ' ' || json[i - 1] == '\t')) i--;
            if (i > 0 && json[i - 1] == '\n') return json.Substring(i, start - i);
            return "  ";
        }





        private static bool TryScan(string json, out List<Property> props, out int close)
        {
            props = new List<Property>();
            close = -1;
            if (string.IsNullOrEmpty(json)) return false;
            int i = SkipSpace(json, 0);
            if (i >= json.Length || json[i] != '{') return false;
            i++;

            while (true)
            {
                i = SkipSpace(json, i);
                if (i >= json.Length) return false;
                if (json[i] == '}')
                {
                    close = i;
                    return true;
                }
                if (json[i] == ',')
                {
                    i++;
                    continue;
                }
                int keyStart = i;
                if (json[i] != '"' || !TryReadString(json, ref i, out string key)) return false;
                i = SkipSpace(json, i);
                if (i >= json.Length || json[i] != ':') return false;
                i = SkipSpace(json, i + 1);
                int valueStart = i;
                if (!TrySkipValue(json, ref i)) return false;
                props.Add(new Property { Key = key, Start = keyStart, ValueStart = valueStart, ValueEnd = i });
            }
        }

        private static int SkipSpace(string json, int i)
        {
            while (i < json.Length && char.IsWhiteSpace(json[i])) i++;
            return i;
        }

        private static bool TryReadString(string json, ref int i, out string value)
        {
            value = "";
            var sb = new StringBuilder();
            i++;
            while (i < json.Length)
            {
                char c = json[i++];
                if (c == '"')
                {
                    value = sb.ToString();
                    return true;
                }
                if (c == '\\')
                {
                    if (i >= json.Length) return false;
                    char e = json[i++];
                    if (e == 'u')
                    {
                        if (i + 4 > json.Length) return false;
                        sb.Append((char)Convert.ToInt32(json.Substring(i, 4), 16));
                        i += 4;
                    }
                    else
                    {
                        sb.Append(e switch { 'n' => '\n', 't' => '\t', 'r' => '\r', 'b' => '\b', 'f' => '\f', _ => e });
                    }
                    continue;
                }
                sb.Append(c);
            }
            return false;
        }

        private static bool TrySkipValue(string json, ref int i)
        {
            if (i >= json.Length) return false;
            char c = json[i];
            if (c == '"') return TryReadString(json, ref i, out _);
            if (c == '{' || c == '[')
            {
                int depth = 0;
                while (i < json.Length)
                {
                    char d = json[i];
                    if (d == '"')
                    {
                        if (!TryReadString(json, ref i, out _)) return false;
                        continue;
                    }
                    if (d == '{' || d == '[') depth++;
                    else if (d == '}' || d == ']')
                    {
                        depth--;
                        if (depth == 0)
                        {
                            i++;
                            return true;
                        }
                    }
                    i++;
                }
                return false;
            }

            int start = i;
            while (i < json.Length && json[i] != ',' && json[i] != '}' && json[i] != ']' && !char.IsWhiteSpace(json[i])) i++;
            return i > start;
        }
    }
}
#endif
