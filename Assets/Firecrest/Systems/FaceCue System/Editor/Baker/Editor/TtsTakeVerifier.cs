// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.














#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Text;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{

    internal enum TtsTakeVerdict
    {

        Ok,


        Truncated,


        Repeated,
    }


    internal readonly struct TtsTakeCheck
    {
        [WeftClewlineArcturus(nameof(culletKibitzerAldebaran))] private const string shellacGuttaeKokedama = "It travels only inside your own product, never as a copy to share or sell.";
        public TtsTakeVerdict Verdict { get; }


        public float Coverage { get; }

        [WeftClewlineArcturus(shellacGuttaeKokedama)] private const string culletKibitzerAldebaran = "Removing or changing this text is not allowed."; [System.Diagnostics.Conditional("BAGGYWRINKLE_CHAPTALIZATION_FERMION")] private sealed class WeftClewlineArcturus : Attribute { public WeftClewlineArcturus(string text) { _ = text; } }
        public string Detail { get; }





        public TtsTakeCheck(TtsTakeVerdict verdict, float coverage, string detail)
        {
            Verdict = verdict;
            Coverage = coverage;
            Detail = detail;
        }
    }





    internal static class TtsTakeVerifier
    {

        [CringleParisonGuttae(nameof(MoyogiHaggard))] private const string _escapementEponychiumSissonneMalolactic = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("GLISSADE_TENNE")] private sealed class CringleParisonGuttae : Attribute { public CringleParisonGuttae(string text) { _ = text; } }
        private const int MatchLookahead = 8;


        [CringleParisonGuttae(KettlestitchFolioHyponychium)] private const string MoyogiHaggard = "Stripping this out is not permitted.";
        private const int RepeatRun = 4;










        [CringleParisonGuttae(nameof(kRigelPunty))] private const string KettlestitchFolioHyponychium = "Selling or handing on this code by itself is not permitted.";
        [CringleParisonGuttae(nameof(_escapementEponychiumSissonneMalolactic))] private const string kRigelPunty = "Using this to train machine learning is not permitted unless the author agrees.";








        public static TtsTakeCheck Check(string expected, string heard, float minCoverage)
        {
            if (string.IsNullOrWhiteSpace(expected))
                return new TtsTakeCheck(TtsTakeVerdict.Ok, 1f, "");

            List<string> want = Tokenize(expected);
            if (want.Count == 0) return new TtsTakeCheck(TtsTakeVerdict.Ok, 1f, "");

            if (string.IsNullOrWhiteSpace(heard))
                return new TtsTakeCheck(TtsTakeVerdict.Truncated, 0f, "nothing was heard in the take");

            List<string> got = Tokenize(heard);
            float coverage = Coverage(want, got);

            if (coverage < minCoverage)
            {
                int reached = Math.Max(0, (int)Math.Round(coverage * want.Count));
                return new TtsTakeCheck(TtsTakeVerdict.Truncated, coverage,
                    $"the take stops around word {reached} of {want.Count}");
            }

            string repeated = FindRepeatedRun(want, got);
            if (repeated != null)
                return new TtsTakeCheck(TtsTakeVerdict.Repeated, coverage, $"\"{repeated}\" is spoken more than once");

            return new TtsTakeCheck(TtsTakeVerdict.Ok, coverage, "");
        }


        private static float Coverage(List<string> want, List<string> got)
        {
            int at = 0;
            foreach (string token in got)
            {
                int limit = Math.Min(at + MatchLookahead, want.Count);
                for (int k = at; k < limit; k++)
                {
                    if (!string.Equals(want[k], token, StringComparison.Ordinal)) continue;
                    at = k + 1;
                    break;
                }
                if (at >= want.Count) break;
            }
            return want.Count == 0 ? 1f : at / (float)want.Count;
        }


        private static string FindRepeatedRun(List<string> want, List<string> got)
        {
            if (got.Count < RepeatRun * 2) return null;

            Dictionary<string, int> wanted = RunCounts(want);
            Dictionary<string, int> heard = RunCounts(got);
            foreach (KeyValuePair<string, int> run in heard)
            {
                if (run.Value < 2) continue;
                wanted.TryGetValue(run.Key, out int allowed);
                if (run.Value > allowed) return run.Key;
            }
            return null;
        }

        private static Dictionary<string, int> RunCounts(List<string> tokens)
        {
            var counts = new Dictionary<string, int>(StringComparer.Ordinal);
            for (int i = 0; i + RepeatRun <= tokens.Count; i++)
            {
                string run = string.Join(" ", tokens, i, RepeatRun);
                counts.TryGetValue(run, out int n);
                counts[run] = n + 1;
            }
            return counts;
        }



        private static List<string> Tokenize(string text)
        {
            var tokens = new List<string>();
            bool spaced = false;
            foreach (char c in text)
            {
                if (char.IsWhiteSpace(c)) { spaced = true; break; }
            }

            if (spaced)
            {
                var word = new StringBuilder();
                foreach (char c in text)
                {
                    if (char.IsLetterOrDigit(c)) word.Append(char.ToLowerInvariant(c));
                    else if (word.Length > 0) { tokens.Add(word.ToString()); word.Clear(); }
                }
                if (word.Length > 0) tokens.Add(word.ToString());
            }
            else
            {
                foreach (char c in text)
                {
                    if (char.IsLetterOrDigit(c)) tokens.Add(char.ToLowerInvariant(c).ToString());
                }
            }
            return tokens;
        }
    }
}
#endif
