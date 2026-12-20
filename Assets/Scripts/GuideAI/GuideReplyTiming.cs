using System;
using System.Collections.Generic;

namespace Bnu.GuideAI
{
    // One timing record per visitor turn. Keep only monotonic offsets, never
    // credentials, visitor audio or conversation text in the diagnostics.
    internal sealed class GuideReplyTiming
    {
        readonly double submitted;
        readonly Dictionary<string, int> stamps = new();
        int firstSample = -1, window;
        long power;
        internal int RemovedSamples;
        internal bool Started => stamps.ContainsKey("start");
        internal GuideReplyTiming(double submitted) { this.submitted = submitted; }

        internal void Mark(string key)
        {
            if (!stamps.ContainsKey(key))
                stamps[key] = (int)Math.Round((GuideDialogue.Clock - submitted) * 1000);
        }

        internal void Inspect(byte[] bytes, int priorSamples)
        {
            if (firstSample >= 0) return;
            Mark("pcm");
            const int frame = GuideReply.SampleRate / 100;
            for (int i = 0; i < bytes.Length; i += 2)
            {
                int value = (short)(bytes[i] | (bytes[i + 1] << 8));
                power += (long)value * value;
                if (++window != frame) continue;
                if (power >= frame * 327.68 * 327.68)
                {
                    firstSample = priorSamples + i / 2 + 1 - frame;
                    Mark("signalReceived");
                    return;
                }
                power = window = 0;
            }
        }

        internal void Observe(int sample)
        {
            if (firstSample >= 0 && sample >= firstSample) Mark("audibleCursor");
        }

        public override string ToString()
        {
            var result = new System.Text.StringBuilder();
            foreach (var stamp in stamps)
                result.Append(stamp.Key).Append('=').AppendLine(stamp.Value.ToString());
            return result.Append("trimSamples=").AppendLine(RemovedSamples.ToString())
                .Append("signalSample=").Append(firstSample).ToString();
        }
    }
}
