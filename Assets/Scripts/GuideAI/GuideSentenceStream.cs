using System;
using System.Collections.Generic;
using System.Text;

namespace Bnu.GuideAI
{
    internal sealed class GuideSentenceStream
    {
        readonly StringBuilder pending = new StringBuilder();
        readonly Func<string, bool> valid;
        readonly Action<string, GuideExpression?, string> deliver;
        readonly List<(int offset, GuideExpression? face, string animation)> cues = new();
        internal string Delivered { get; private set; } = "";
        internal bool Blocked { get; private set; }
        internal string Rejected => pending.ToString();
        internal GuideSentenceStream(Func<string, bool> valid, Action<string, GuideExpression?, string> deliver)
        { this.valid = valid; this.deliver = deliver; }
        internal void Append(string text, GuideExpression? face = null, string animation = null)
        {
            // Each closed model object owns a cue even if a short prefix is still held.
            bool first = true;
            foreach (char c in text)
            {
                if (!Blocked && (first || cues.Count == 0))
                {
                    cues.Add((pending.Length, face, first || animation == "none" ? animation : "auto"));
                    first = false;
                }
                pending.Append(c);
                if (Blocked) continue;
                if ("。！？!?；;\n".IndexOf(c) >= 0) Flush();
                else if (pending.Length > 160) Blocked = true;
            }
        }
        internal void Finish() { if (!Blocked) Flush(true); }
        void Flush(bool final = false)
        {
            string raw = pending.ToString();
            string sentence = raw.Trim();
            if (sentence.Length == 0) { pending.Clear(); cues.Clear(); return; }
            // Hold underspecified opening fragments until the next sentence or the final mode decision.
            // This is a length gate, not keyword-based intent selection; short final answers still pass.
            if (!final && Delivered.Length == 0 && sentence.Length < 8) return;
            if (!valid(Delivered + sentence)) { Blocked = true; return; }
            // The already delivered prefix is never changed or replayed during a repair.
            Delivered += sentence;
            // A very short greeting may have been held until the next approved
            // sentence. Preserve both cues without bypassing the validation gate.
            for (int i = 0; i < cues.Count; i++)
            {
                int end = i + 1 < cues.Count ? cues[i + 1].offset : raw.Length;
                string piece = raw.Substring(cues[i].offset, end - cues[i].offset).Trim();
                if (piece.Length > 0) deliver(piece, cues[i].face, cues[i].animation);
            }
            pending.Clear();
            cues.Clear();
        }
        internal void BeginRepair() { pending.Clear(); cues.Clear(); Blocked = false; }
    }
}
