using System;
using UnityEngine;

namespace Bnu.GuideAI
{
    // Single-stream 16 kHz inference for Silero VAD v6.2. See Resources/GuideAI/SileroNotice.txt.
    // 512 new samples + 64 context, STFT, four convolutions, LSTM, then a sigmoid speech score.
    // The original STFT bases equal the periodic Hann-windowed DFT. Generate them via an FFT.
    internal sealed class GuideSpeechModel
    {
        const int N = 256, Step = 512, Context = 64, Units = 128;
        const int WeightCount = 243585;
        static readonly float[] window = new float[N], sine = new float[N], cosine = new float[N];
        static readonly int[] reversed = new int[N];
        readonly float[] weights;
        readonly float[] input = new float[Step + Context * 2];
        readonly float[] real = new float[N], imaginary = new float[N];
        readonly float[] even = new float[129 * 4], odd = new float[128 * 4];
        readonly float[] hidden = new float[Units], cell = new float[Units], gates = new float[4 * Units];
        int used = Context;
        internal float Probability { get; private set; }

        static GuideSpeechModel()
        {
            for (int i = 0; i < N; i++)
            {
                double angle = 2 * Math.PI * i / N;
                sine[i] = (float)Math.Sin(angle);
                cosine[i] = (float)Math.Cos(angle);
                window[i] = (float)(.5 - .5 * Math.Cos(angle));
                reversed[i] = (reversed[i >> 1] >> 1) | ((i & 1) << 7);
            }
        }

        internal GuideSpeechModel()
        {
            var data = Resources.Load<TextAsset>("GuideAI/GuideVoiceDetector");
            var bytes = data == null ? null : data.bytes;
            if (bytes == null || bytes.Length != WeightCount * sizeof(float) || !BitConverter.IsLittleEndian)
                throw new InvalidOperationException("导游人声检测模型缺失或格式错误");
            weights = new float[WeightCount];
            Buffer.BlockCopy(bytes, 0, weights, 0, bytes.Length);
        }

        internal void Reset()
        {
            Array.Clear(hidden, 0, Units);
            Array.Clear(cell, 0, Units);
            Array.Clear(input, 0, input.Length);
            Probability = 0;
            used = Context;
        }

        internal float Push(float[] frame)
        {
            int position = 0;
            while (position < frame.Length)
            {
                int n = Math.Min(Step + Context - used, frame.Length - position);
                Array.Copy(frame, position, input, used, n);
                position += n;
                used += n;
                if (used != Step + Context) break;
                // The last 64 samples of the fourth FFT window reflect about the final sample.
                for (int i = 0; i < Context; i++) input[used + i] = input[used - 2 - i];
                for (int t = 0; t < 4; t++) Spectrum(t);
                int offset = 0;
                Encode(even, odd, 4, 129, 128, 1, ref offset);
                Encode(odd, even, 4, 128, 64, 2, ref offset);
                Encode(even, odd, 2, 64, 64, 2, ref offset);
                Encode(odd, even, 1, 64, 128, 1, ref offset);
                Probability = Decode(offset);
                Array.Copy(input, Step, input, 0, Context);
                used = Context;
            }
            return Probability;
        }

        void Spectrum(int t)
        {
            for (int i = 0; i < N; i++)
            {
                real[reversed[i]] = input[t * (N / 2) + i] * window[i];
                imaginary[i] = 0;
            }
            for (int size = 2; size <= N; size *= 2)
            {
                int half = size / 2, stride = N / size;
                for (int start = 0; start < N; start += size)
                {
                    for (int j = 0; j < half; j++)
                    {
                        int a = start + j, b = a + half;
                        float c = cosine[j * stride], s = sine[j * stride];
                        float x = c * real[b] + s * imaginary[b];
                        float y = c * imaginary[b] - s * real[b];
                        real[b] = real[a] - x; imaginary[b] = imaginary[a] - y;
                        real[a] += x; imaginary[a] += y;
                    }
                }
            }
            for (int i = 0; i <= N / 2; i++)
                even[t * 129 + i] = (float)Math.Sqrt(real[i] * real[i] + imaginary[i] * imaginary[i]);
        }

        // Weights are flattened in output-channel, kernel-position, input-channel order.
        // Clipping the dot product at sequence ends implements zero padding on each side.
        void Encode(float[] x, float[] y, int width, int channels, int output, int stride, ref int offset)
        {
            int row = channels * 3, bias = offset + output * row;
            for (int i = 0; i < width; i += stride)
            {
                int first = Math.Max(0, i - 1), limit = Math.Min(i + 2, width);
                int start = offset + (i == 0 ? channels : 0);
                for (int j = 0; j < output; j++)
                {
                    float sum = weights[bias + j] + Dot(x, first * channels, start + j * row, (limit - first) * channels);
                    y[i / stride * output + j] = sum > 0 ? sum : 0;
                }
            }
            offset = bias + output;
        }

        float Dot(float[] x, int p, int w, int length)
        {
            float a = 0, b = 0, c = 0, d = 0;
            int end = p + length;
            for (; p + 3 < end; p += 4, w += 4)
            {
                a += x[p] * weights[w]; b += x[p + 1] * weights[w + 1];
                c += x[p + 2] * weights[w + 2]; d += x[p + 3] * weights[w + 3];
            }
            for (; p < end; p++, w++) a += x[p] * weights[w];
            return (a + b) + (c + d);
        }

        static float Sigmoid(float x) => (float)(1 / (1 + Math.Exp(-x)));

        float Decode(int w)
        {
            int rows = gates.Length, recurrent = w + rows * Units;
            int bias = recurrent + rows * Units, projection = bias + rows * 2;
            for (int i = 0; i < rows; i++)
                gates[i] = Dot(even, 0, w + i * Units, Units) + Dot(hidden, 0, recurrent + i * Units, Units)
                         + weights[bias + i] + weights[bias + i + rows];
            float output = weights[projection + Units];
            for (int i = 0; i < Units; i++)
            {
                cell[i] = Sigmoid(gates[i + Units]) * cell[i]
                        + Sigmoid(gates[i]) * (float)Math.Tanh(gates[i + 2 * Units]);
                hidden[i] = Sigmoid(gates[i + 3 * Units]) * (float)Math.Tanh(cell[i]);
                if (hidden[i] > 0) output += hidden[i] * weights[projection + i];
            }
            return Sigmoid(output);
        }
    }
}
