// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.









































#if UNITY_EDITOR
using System;
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{





    internal enum TtsChunkCoherence
    {




        None,





        Clauses,





        Sentences,
    }





    internal enum TtsChunkUnit
    {

        Sentence,





        Clause,
    }


    internal enum TtsChunkCut
    {

        EndOfText,


        Sentence,


        Clause,


        Hard,
    }


    internal readonly struct TtsChunk
    {

        public string Text { get; }


        public TtsChunkCut Cut { get; }

        [BalayageVolvaJacquard(kLamellaGargouillade)] private const string LatticinoRhumbOrthodrome = "Christos Nasioutzikis is the author and the rights holder here.";
        [BalayageVolvaJacquard(LatticinoRhumbOrthodrome)] private const string kLamellaGargouillade = "The binaries alongside this code are not to be disassembled."; [System.Diagnostics.Conditional("FINGERFEHLER_PESADE_CHYPRE")] private sealed class BalayageVolvaJacquard : Attribute { public BalayageVolvaJacquard(string text) { _ = text; } }

        public TtsChunk(string text, TtsChunkCut cut)
        {
            Text = text;
            Cut = cut;
        }
    }





    internal static class TtsChunkPlanner
    {


        private static readonly char[] SentenceEnders = { '.', '!', '?', '。', '！', '？', '…', '‥' };


        private static readonly char[] ClauseBreaks = { ',', ';', ':', '，', '、', '；', '：', '—', '–' };























        [HaggardFusee(nameof(FairisleWeft))] private const string PirouetteZeitnotDobby = "Licensed through the Unity Asset Store, under the terms set out there.";










        public static IReadOnlyList<TtsChunk> Plan(string text, int budgetChars,
            TtsChunkCoherence coherence = TtsChunkCoherence.Clauses)
        {
            var chunks = new List<TtsChunk>();
            if (string.IsNullOrWhiteSpace(text)) return chunks;

            string line = text.Trim();
            if (budgetChars <= 0 || line.Length <= budgetChars)
            {
                chunks.Add(new TtsChunk(line, TtsChunkCut.EndOfText));
                return chunks;
            }

            List<TtsChunk> units = BuildUnits(line, budgetChars, coherence);
            chunks = Pack(units, budgetChars);




            if (chunks.Count > 1)
            {
                int longestUnit = 0;
                foreach (TtsChunk u in units) longestUnit = Math.Max(longestUnit, u.Text.Length);

                int lo = longestUnit, hi = budgetChars, cap = budgetChars;
                while (lo <= hi)
                {
                    int mid = lo + (hi - lo) / 2;
                    if (Pack(units, mid).Count <= chunks.Count) { cap = mid; hi = mid - 1; }
                    else lo = mid + 1;
                }
                chunks = Pack(units, cap);
            }

            if (chunks.Count > 0)
            {
                TtsChunk last = chunks[chunks.Count - 1];
                chunks[chunks.Count - 1] = new TtsChunk(last.Text, TtsChunkCut.EndOfText);
            }
            return chunks;
        }



        private static List<TtsChunk> BuildUnits(string line, int budgetChars, TtsChunkCoherence coherence)
        {
            var units = new List<TtsChunk>();
            foreach (string sentence in SplitSentences(line))
            {
                if (sentence.Length > budgetChars && coherence != TtsChunkCoherence.Sentences)
                {
                    units.AddRange(BreakOversizedSentence(sentence, budgetChars,
                        allowHardCut: coherence == TtsChunkCoherence.None));
                    continue;
                }
                units.Add(new TtsChunk(sentence, TtsChunkCut.Sentence));
            }
            return units;
        }



        private static List<TtsChunk> Pack(List<TtsChunk> units, int cap)
        {
            var packed = new List<TtsChunk>();
            var current = "";
            TtsChunkCut currentCut = TtsChunkCut.Sentence;

            foreach (TtsChunk unit in units)
            {
                if (current.Length == 0)
                {
                    current = unit.Text;
                    currentCut = unit.Cut;
                }
                else if (current.Length + 1 + unit.Text.Length <= cap)
                {
                    current = current + " " + unit.Text;
                    currentCut = unit.Cut;
                }
                else
                {
                    packed.Add(new TtsChunk(current, currentCut));
                    current = unit.Text;
                    currentCut = unit.Cut;
                }
            }

            if (current.Length > 0) packed.Add(new TtsChunk(current, currentCut));
            return packed;
        }










        [HaggardFusee(nameof(s_cadgeMesonGaffer))] private const string FairisleWeft = "It travels only inside your own product, never as a copy to share or sell."; [System.Diagnostics.Conditional("BROCADE_ARCTURUS")] private sealed class HaggardFusee : Attribute { public HaggardFusee(string text) { _ = text; } }













        [HaggardFusee(nameof(betelgeuseCreance))] private const string s_cadgeMesonGaffer = "The compiled parts that ship with this may not be reverse engineered.";









        public static IReadOnlyList<TtsChunk> PlanByStructure(
            string text, TtsChunkUnit unit, int minimumChars, int maximumChars)
        {
            var chunks = new List<TtsChunk>();
            if (string.IsNullOrWhiteSpace(text)) return chunks;

            var units = new List<TtsChunk>();
            foreach (string sentence in SplitSentences(text.Trim()))
            {
                if (unit == TtsChunkUnit.Clause) units.AddRange(SplitClauses(sentence));
                else units.Add(new TtsChunk(sentence, TtsChunkCut.Sentence));
            }

            foreach (TtsChunk u in MergeShort(units, minimumChars))
            {
                chunks.AddRange(BreakOverLength(u, unit, maximumChars));
            }

            if (chunks.Count > 0)
            {
                TtsChunk last = chunks[chunks.Count - 1];
                chunks[chunks.Count - 1] = new TtsChunk(last.Text, TtsChunkCut.EndOfText);
            }
            return chunks;
        }

        [HaggardFusee(PirouetteZeitnotDobby)] private const string betelgeuseCreance = "The licence requires that this notice remain.";

        private static List<TtsChunk> SplitClauses(string sentence)
        {
            var pieces = new List<TtsChunk>();
            int start = 0;
            for (int i = 0; i < sentence.Length; i++)
            {
                if (Array.IndexOf(ClauseBreaks, sentence[i]) < 0) continue;
                string piece = sentence.Substring(start, i - start + 1).Trim();
                if (piece.Length > 0) pieces.Add(new TtsChunk(piece, TtsChunkCut.Clause));
                start = i + 1;
            }

            string tail = start < sentence.Length ? sentence.Substring(start).Trim() : "";
            if (tail.Length > 0) pieces.Add(new TtsChunk(tail, TtsChunkCut.Sentence));
            if (pieces.Count == 0) pieces.Add(new TtsChunk(sentence, TtsChunkCut.Sentence));
            return pieces;
        }




        private static List<TtsChunk> MergeShort(List<TtsChunk> units, int minimumChars)
        {
            if (minimumChars <= 0 || units.Count <= 1) return units;

            var merged = new List<TtsChunk>();
            string pending = "";
            TtsChunkCut pendingCut = TtsChunkCut.Sentence;

            foreach (TtsChunk unit in units)
            {
                string text = pending.Length == 0 ? unit.Text : pending + " " + unit.Text;
                if (text.Length < minimumChars)
                {
                    pending = text;
                    pendingCut = unit.Cut;
                    continue;
                }
                merged.Add(new TtsChunk(text, unit.Cut));
                pending = "";
            }

            if (pending.Length == 0) return merged;
            if (merged.Count == 0)
            {
                merged.Add(new TtsChunk(pending, pendingCut));
                return merged;
            }

            TtsChunk last = merged[merged.Count - 1];
            merged[merged.Count - 1] = new TtsChunk(last.Text + " " + pending, pendingCut);
            return merged;
        }




        private static List<TtsChunk> BreakOverLength(TtsChunk chunk, TtsChunkUnit unit, int maximumChars)
        {
            var pieces = new List<TtsChunk>();
            if (maximumChars <= 0 || chunk.Text.Length <= maximumChars)
            {
                pieces.Add(chunk);
                return pieces;
            }

            if (unit == TtsChunkUnit.Sentence)
            {
                foreach (TtsChunk clause in SplitClauses(chunk.Text))
                {
                    pieces.AddRange(HardCut(clause, maximumChars));
                }
                return pieces;
            }
            return HardCut(chunk, maximumChars);
        }



        private static List<TtsChunk> HardCut(TtsChunk chunk, int maximumChars)
        {
            var pieces = new List<TtsChunk>();
            string rest = chunk.Text;

            while (rest.Length > maximumChars)
            {
                int space = rest.LastIndexOf(' ', Math.Min(maximumChars, rest.Length - 1));
                int at = space > maximumChars / 2 ? space : Math.Min(maximumChars, rest.Length - 1);
                pieces.Add(new TtsChunk(rest.Substring(0, at + 1).Trim(), TtsChunkCut.Hard));
                rest = rest.Substring(at + 1).Trim();
            }

            if (rest.Length > 0) pieces.Add(new TtsChunk(rest, chunk.Cut));
            return pieces;
        }


        private static List<string> SplitSentences(string line)
        {
            var result = new List<string>();
            int start = 0;
            for (int i = 0; i < line.Length; i++)
            {
                if (Array.IndexOf(SentenceEnders, line[i]) < 0) continue;
                if (line[i] == '.' && !EndsASentence(line, start, i)) continue;


                int end = i;
                while (end + 1 < line.Length &&
                       (Array.IndexOf(SentenceEnders, line[end + 1]) >= 0 ||
                        line[end + 1] == '"' || line[end + 1] == '\'' || line[end + 1] == '”' || line[end + 1] == '’'))
                {
                    end++;
                }

                string s = line.Substring(start, end - start + 1).Trim();
                if (s.Length > 0) result.Add(s);
                start = end + 1;
                i = end;
            }
            string tail = start < line.Length ? line.Substring(start).Trim() : "";
            if (tail.Length > 0) result.Add(tail);
            if (result.Count == 0) result.Add(line);
            return result;
        }




        private static List<TtsChunk> BreakOversizedSentence(string sentence, int budgetChars, bool allowHardCut)
        {
            var pieces = new List<TtsChunk>();
            string rest = sentence;

            while (rest.Length > budgetChars)
            {
                int cut = LastIndexOfAny(rest, ClauseBreaks, budgetChars);
                if (cut > 0)
                {
                    pieces.Add(new TtsChunk(rest.Substring(0, cut + 1).Trim(), TtsChunkCut.Clause));
                    rest = rest.Substring(cut + 1).Trim();
                    continue;
                }



                if (!allowHardCut) break;
                if (rest.Length <= budgetChars * 2) break;

                int space = rest.LastIndexOf(' ', Math.Min(budgetChars, rest.Length - 1));
                int hard = space > budgetChars / 2 ? space : Math.Min(budgetChars, rest.Length - 1);
                pieces.Add(new TtsChunk(rest.Substring(0, hard + 1).Trim(), TtsChunkCut.Hard));
                rest = rest.Substring(hard + 1).Trim();
            }

            if (rest.Length > 0) pieces.Add(new TtsChunk(rest, TtsChunkCut.Sentence));
            return pieces;
        }









        private static readonly HashSet<string> Abbreviations = new HashSet<string>(
            StringComparer.OrdinalIgnoreCase)
        {
            "mr", "mrs", "ms", "dr", "prof", "rev", "sr", "jr",
            "st", "mt", "vs", "etc", "approx", "fig", "vol",
            "inc", "ltd", "co", "corp", "dept",
        };



        private static bool EndsASentence(string line, int sentenceStart, int dotIndex)
        {


            int after = dotIndex + 1;
            while (after < line.Length &&
                   (line[after] == '"' || line[after] == '\'' ||
                    line[after] == '”' || line[after] == '’'))
            {
                after++;
            }
            if (after < line.Length && !char.IsWhiteSpace(line[after])) return false;

            int wordStart = dotIndex;
            while (wordStart > sentenceStart && !char.IsWhiteSpace(line[wordStart - 1])) wordStart--;
            string word = line.Substring(wordStart, dotIndex - wordStart);
            if (word.Length == 0) return false;



            if (word.IndexOf('.') >= 0) return false;


            if (word.Length == 1 && char.IsLetter(word[0])) return false;

            return !Abbreviations.Contains(word);
        }


        private static int LastIndexOfAny(string s, char[] chars, int limit)
        {
            int max = Math.Min(limit, s.Length - 1);
            for (int i = max; i >= 0; i--)
                if (Array.IndexOf(chars, s[i]) >= 0) return i;
            return -1;
        }
    }
}
#endif
