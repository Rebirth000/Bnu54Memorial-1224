using System;

namespace Bnu.GuideAI
{
    // One instance per live input. The caller supplies actual playback (not queued speech)
    // and 20 ms blocks of microphone samples, both mono and resampled to 16 kHz.
    internal sealed class GuideSpeechDetector : IDisposable
    {
        const int Frame = 320;
        readonly GuideSpeechModel model = new GuideSpeechModel();
        readonly GuideEchoFilter echo = new GuideEchoFilter();
        float floor = .0008f;

        internal void Reference(float[] mono, int offset, int count) => echo.Append(mono, offset, count);

        internal bool Detect(float[] mono, bool playing)
        {
            if (mono == null || mono.Length != Frame) throw new ArgumentException("Expected 20 ms at 16 kHz.");
            bool echoOnly = echo.Suppress(mono);
            float p = model.Push(mono);
            float energy = 0;
            for (int i = 0; i < Frame; i++) energy += mono[i] * mono[i];
            float level = (float)Math.Sqrt(energy / Frame);
            if (!playing && !echoOnly && p < .12f)
                floor += (Math.Min(.006f, level) - floor) * (level < floor ? .15f : .012f);
            // Bound the recurrent model's trailing activity on silence; adapt to steady ambient sound.
            return !echoOnly && p >= (playing ? .56f : .4f) && level >= Math.Max(.00065f, floor * 1.45f);
        }

        internal void Reset()
        {
            echo.Reset();
            model.Reset();
            floor = .0008f;
        }
        public void Dispose() => Reset();
    }

    // Suppress correlated playback before speech detection and ASR. A device delay is
    // measured on each block, because playback and microphone packets cross frame boundaries.
    internal sealed class GuideEchoFilter
    {
        const int N = 320, History = 16384, Mask = History - 1;
        const int Down = 4, Search = 9600; // up to 600 ms of acoustic and capture latency
        readonly float[] reference = new float[2 * History], features = new float[2 * History / Down];
        readonly float[] input = new float[N / Down];
        // Positions advance with microphone time; playback can arrive in irregular batches.
        struct Path
        {
            public int Offset;
            public int Quality;
        }
        readonly Path[] path = new Path[6];
        int end, age, stale = Search;
        float sum, previous;
        bool appended;

        internal void Append(float[] mono, int offset, int count)
        {
            int limit = offset + count;
            for (int i = offset; i < limit; i++)
            {
                reference[end] = reference[end + History] = mono[i];
                sum += mono[i];
                end = (end + 1) & Mask;
                if ((end & (Down - 1)) != 0) continue;
                int d = ((end - 1) & Mask) / Down;
                features[d] = features[d + History / Down] = sum - previous;
                previous = sum;
                sum = 0;
            }
            if (count > 0) appended = true;
        }

        internal void Reset()
        {
            Array.Clear(reference, 0, reference.Length);
            Array.Clear(features, 0, features.Length);
            Array.Clear(input, 0, input.Length);
            Array.Clear(path, 0, path.Length);
            age = end = 0; stale = Search;
            previous = sum = 0;
            appended = false;
        }

        int Coarse(float[] x)
        {
            // Differentiate after low-pass decimation to avoid spurious matches on voiced vowels.
            float prev = 0;
            for (int i = 0; i < N; i += Down)
            {
                float s = x[i] + x[i + 1] + x[i + 2] + x[i + 3];
                input[i / Down] = i == 0 ? 0 : s - prev;
                prev = s;
            }
            int stop = (History + end - N) / Down;
            int start = stop - Search / Down;
            double energy = 1e-7;
            for (int i = start; i < start + input.Length; i++) energy += features[i] * features[i];
            double best = 0;
            int offset = stop;
            for (int d = start; d <= stop; d++)
            {
                if (energy > 1e-5f)
                {
                    float dot = 0;
                    for (int j = 0; j < input.Length; j++) dot += input[j] * features[d + j];
                    if (dot * dot > best * energy)
                    {
                        best = dot * dot / energy;
                        offset = d;
                    }
                }
                energy -= features[d] * features[d];
                if (d < stop) energy += features[d + input.Length] * features[d + input.Length];
            }
            return offset * Down;
        }

        internal bool Suppress(float[] x)
        {
            // Keep recent reference through the echo tail. Don't match an old reply indefinitely.
            if (appended) stale = 0;
            else if (stale >= Search) return false;
            else stale += N;
            appended = false;
            int valid = 0;
            age = (age + 1) % 20;
            for (int i = 0; i < path.Length; i++)
            {
                if (age == 0 && path[i].Quality > 0) path[i].Quality--;
                if (path[i].Quality == 0) continue;
                int behind = (end - path[i].Offset - N) & Mask;
                if (behind < N || behind > Search + N) { path[i] = default(Path); continue; }
                path[i].Offset = History + end - behind;
                if (path[i].Quality > 3) valid++;
            }
            float energy = 0;
            for (int i = 0; i < N; i++) energy += x[i] * x[i];
            if (energy < N * .00025f * .00025f) return false;
            float residual = energy;
            // Remove known paths, then look for new echoes in the remaining signal.
            for (int k = 0; k < 3; k++)
            {
                float explained = 0, gain = 0;
                int best = 0;
                for (int i = 0; i < path.Length; i++)
                    if (path[i].Quality > 0)
                        Match(x, path[i].Offset, 0, ref explained, ref gain, ref best);
                if (explained < residual * .45f)
                    Match(x, Coarse(x), Down, ref explained, ref gain, ref best);
                if (explained < residual * .45f) break;
                Register(best);
                for (int i = 0; i < N; i++) x[i] -= gain * reference[best + i];
                residual -= explained;
                if (residual < .002f * energy) break;
            }
            if (valid > 0 && residual > .002f * energy)
            {
                // Refit the path gains jointly. The visitor's spectrum generally remains
                // uncorrelated with the small set of established reflection delays.
                for (int pass = 0; pass < 3; pass++)
                {
                    for (int j = 0; j < path.Length; j++)
                    {
                        if (path[j].Quality < 2) continue;
                        float gain = 0, explained = 0;
                        int pos = 0;
                        Match(x, path[j].Offset, 0, ref explained, ref gain, ref pos);
                        for (int i = 0; i < N; i++) x[i] -= gain * reference[pos + i];
                        residual -= explained;
                    }
                }
            }
            if (residual > energy * (valid > 2 ? .07f : .20f)) return false;
            Array.Clear(x, 0, N);
            return true;
        }

        void Register(int pos)
        {
            int weakest = 0;
            for (int i = 0; i < path.Length; i++)
            {
                if (path[i].Quality < path[weakest].Quality) weakest = i;
                if (path[i].Quality == 0 || path[i].Offset != pos) continue;
                path[i].Quality = Math.Min(16, path[i].Quality + 1);
                return;
            }
            path[weakest] = new Path { Offset = pos, Quality = 1 };
        }

        void Match(float[] x, int center, int radius, ref float explained, ref float gain, ref int best)
        {
            for (int d = center - radius; d <= Math.Min(center + radius, History + end - N); d++)
            {
                float power = 1e-7f, dot = 0;
                for (int i = 0; i < N; i++)
                {
                    float s = reference[d + i];
                    power += s * s;
                    dot += s * x[i];
                }
                if (power < 1e-5f || dot * dot <= explained * power) continue;
                gain = dot / power;
                explained = dot * gain;
                best = d;
            }
        }
    }
}
