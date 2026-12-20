using System.Collections.Generic;
using Firecrest.Systems.FaceCue;
using UnityEngine;

namespace Bnu.GuideAI
{
    // Read only the portion of the reply already received. FaceCue combines these
    // short accents with gaze, blinks and the longer sentence expression.
    internal sealed class GuideVoiceBrows
    {
        const int Rate = GuideReply.SampleRate;
        const int Frame = Rate / 25; // 40 ms, 24 kHz mono PCM16
        const int Step = 4;
        const int Window = Frame / Step;
        const int SourceId = 0x47425257;
        enum Accent { None, Lift, Furrow, Open }

        readonly FaceCueResolver resolver;
        readonly List<(SkinnedMeshRenderer mesh, int index, int channel)> bindings = new();
        readonly float[] waveform = new float[Window];
        readonly float[] correlations = new float[81];
        const int Lid = 4, Cheek = 5;
        readonly float[] weights = new float[6];
        GuideReply reply;
        int cursor, lastSample, lastAccent, gap, consecutive, phraseAge;
        int questionStart = -1;
        bool calibrated;
        float pitch, typicalPitch, volume, typicalVolume, strength, attack;
        Accent accent;

        // The gesture layer observes the already analysed audio. No second PCM scan.
        internal bool Beat(GuideReply playing, int sample, out bool falling, out bool pause)
        {
            falling = accent == Accent.Furrow;
            pause = reply == playing && gap >= 4;
            return reply == playing && accent != Accent.None &&
                sample >= lastAccent - Frame * 3 && sample <= lastAccent + Frame * 5;
        }

        public GuideVoiceBrows(FaceCueResolver resolver)
        {
            this.resolver = resolver;
            if (!resolver) return;
            var shapes = new[] { "Brow_Raise_In", "Brow_Raise_Outer", "Brow_Down", "Brow_Lateral",
                "Eye_LowerLid_Up", "Eye_Cheek_Raise" };
            foreach (var mesh in resolver.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (!mesh.sharedMesh) continue;
                for (int i = 0; i < shapes.Length; ++i)
                {
                    Bind(mesh, shapes[i] + "_L", i);
                    Bind(mesh, shapes[i] + "_R", i);
                }
            }
        }

        void Bind(SkinnedMeshRenderer mesh, string name, int channel)
        {
            int index = mesh.sharedMesh.GetBlendShapeIndex(name);
            if (index >= 0) bindings.Add((mesh, index, channel));
        }

        public void Reset()
        {
            reply = null;
            accent = Accent.None;
            questionStart = -1;
            calibrated = false;
            gap = consecutive = phraseAge = 0;
            typicalVolume = -24f;
        }

        public void Tick(GuideReply playing, int sample, GuideExpression expression)
        {
            if (playing == null || !resolver || !resolver.isActiveAndEnabled || AudioListener.pause)
            {
                Reset();
                return;
            }

            if (reply != playing || sample < lastSample || sample - lastSample > Rate / 4)
            {
                Reset();
                reply = playing;
                cursor = lastAccent = sample;
            }
            lastSample = sample;
            if (expression != GuideExpression.Question) questionStart = -1;
            else if (questionStart < 0) questionStart = sample;

            // Use up to 160 ms of buffered speech to put the rise near the accent.
            // Never wait for a packet or advance on wall time during a stall.
            int available = Mathf.Min(playing.SampleCount, sample + 4 * Frame);
            while (cursor + Frame <= available)
            {
                Analyse(playing.Pcm, cursor, expression);
                cursor += Frame;
            }
            if (accent == Accent.None) return;

            float age = (sample - lastAccent) / (float)Rate + .16f;
            float release = accent == Accent.Furrow ? .62f : .53f;
            if (age > release + .82f) return;
            float gain = strength;
            // A lift may have started just before a caption boundary. Fade its
            // remaining contribution as Curious takes over, without a hard cut.
            if (questionStart >= 0 && accent != Accent.Furrow && lastAccent < questionStart + 4 * Frame)
                gain *= Mathf.SmoothStep(1f, 0f, (sample - questionStart) / (.36f * Rate));
            // Gather leads compression. The lower lid follows the accent and the
            // cheek settles last. No pushes to the blink, gaze or speech channels.
            float lead = gain * Pulse(age, attack, release, .59f);
            float follow = gain * Pulse(age - .055f, attack + .035f, release, .65f);
            float lid = gain * Pulse(age - .035f, attack, release - .03f, .52f);
            float cheek = gain * Pulse(age - .09f, attack + .055f, release + .035f, .68f);
            foreach (var (mesh, index, channel) in bindings)
            {
                if (!mesh || weights[channel] <= 0f) continue;
                float amount = channel == Lid ? lid : channel == Cheek ? cheek :
                    channel == 1 || channel == 2 ? follow : lead;
                if (amount > 0f)
                    resolver.PushBlendshape(mesh, index, weights[channel] * amount, BlendshapePushMode.Add, SourceId);
            }
        }

        static float Pulse(float age, float rise, float release, float fall) =>
            Mathf.SmoothStep(0f, 1f, age / rise) * Mathf.SmoothStep(1f, 0f, (age - release) / fall);

        void Analyse(byte[] pcm, int offset, GuideExpression expression)
        {
            float sum = 0, power = 0;
            int pos = offset * 2;
            for (int i = 0; i < Window; ++i)
            {
                int value = 0;
                for (int j = 0; j < Step; ++j, pos += 2)
                    value += (short)(pcm[pos] | pcm[pos + 1] << 8);
                float x = value / (Step * 32768f);
                waveform[i] = x;
                sum += x;
                power += x * x;
            }
            power /= Window;
            float hz = power > .0001f ? EstimatePitch(sum / Window) : 0f;
            if (hz <= 0f)
            {
                if (++gap >= 4) consecutive = 0;
                return;
            }

            float note = 12f * Mathf.Log(hz / 150f, 2f);
            float db = 10f * Mathf.Log10(power);
            if (!calibrated)
            {
                typicalPitch = note;
                calibrated = true;
            }
            if (gap >= 6) phraseAge = 0;
            gap = 0;
            ++phraseAge;
            if (++consecutive == 1) { pitch = note; volume = db; }
            float previous = pitch;
            pitch = Mathf.Lerp(pitch, note, .4f);
            volume = Mathf.Lerp(volume, db, .46f);
            typicalPitch += .04f * Mathf.Clamp(pitch - typicalPitch, -6f, 6f);
            typicalVolume += .04f * Mathf.Clamp(volume - typicalVolume, -8f, 8f);

            // Single syllables and repeated peaks should not keep raising both brows.
            float elapsed = (offset - lastAccent) / (float)Rate;
            if (consecutive < 2 || elapsed < 1.4f) return;
            // Curious already supplies the opening rise. Keep tracking pitch,
            // but don't accent the same syllable again with the voice layer.
            if (questionStart >= 0 && offset - questionStart < 1.4f * Rate) return;
            float height = pitch - typicalPitch, loudness = volume - typicalVolume;
            float slope = pitch - previous;
            Accent next;
            if (phraseAge <= 4 && loudness > 1f && height > 0f)
                next = Accent.Open;
            else if (height > 2.8f && loudness > .8f && slope > -.9f)
                next = Accent.Lift;
            else if ((height < -1.7f && loudness > 1.15f) || (slope < -2f && height < .7f && loudness > 1f))
                next = Accent.Furrow;
            else return;

            if (next == Accent.Furrow && (expression == GuideExpression.Welcome || expression == GuideExpression.Guide))
                next = Accent.Open;
            if (next == accent && elapsed < 2.75f) return;
            lastAccent = offset;
            accent = next;
            strength = Mathf.Clamp(.65f + loudness * .045f + Mathf.Abs(height) * .028f, .72f, 1.1f);
            bool solemn = expression == GuideExpression.Solemn;
            bool question = expression == GuideExpression.Question;
            bool warm = expression == GuideExpression.Welcome || expression == GuideExpression.Guide;
            // Let the stronger accents build over a phrase without increasing
            // their frequency. Curious already holds the outer brow up.
            attack = question ? .5f : next == Accent.Furrow ? .44f : .42f;
            // On this CC5 mesh positive Brow_Lateral draws BOTH brows toward
            // the nose. Reserve it for a furrow and let go on lifts and opens.
            if (next == Accent.Furrow)
                Pose(0, 0, solemn ? 17 : question ? 14 : 24, solemn ? 47 : question ? 42 : 69,
                    solemn ? 8 : 10, solemn ? 5 : 10);
            else if (next == Accent.Open)
                Pose(0, solemn ? 11 : question ? 5 : warm ? 12 : 22, 0, 0, 3,
                    solemn ? 6 : warm ? 11 : question ? 10 : 17);
            else
                Pose(solemn ? 3 : question ? 5 : warm ? 10 : 19,
                    solemn ? 17 : question ? 7 : warm ? 13 : 24, 0, 0, 4,
                    solemn ? 5 : question ? 8 : 13);
        }

        void Pose(float inner, float outer, float down, float lateral, float lid, float cheek)
        {
            weights[0] = inner;
            weights[1] = outer;
            weights[2] = down;
            weights[3] = lateral;
            weights[Lid] = lid;
            weights[Cheek] = cheek;
        }

        // Normalised autocorrelation at 6 kHz. Pick the first strong periodic peak
        // near the best match to avoid interpreting multiples as a pitch drop.
        float EstimatePitch(float mean)
        {
            for (int i = 0; i < Window; i++) waveform[i] -= mean;
            const int width = Window - 80;
            float energy = 0;
            for (int i = 0; i < width; i++) energy += waveform[i] * waveform[i];
            for (int lag = 17; lag <= 80; ++lag)
            {
                float product = 0, other = 0;
                for (int i = 0; i < width; ++i)
                {
                    float b = waveform[i + lag];
                    product += waveform[i] * b;
                    other += b * b;
                }
                correlations[lag] = product / (Mathf.Sqrt(energy * other) + 1e-9f);
            }
            float best = .58f;
            for (int lag = 18; lag < 80; ++lag)
                if (Peak(lag)) best = Mathf.Max(best, correlations[lag]);
            for (int lag = 18; lag < 80; ++lag)
                if (Peak(lag) && correlations[lag] > .58f && correlations[lag] >= best - .08f)
                    return (float)Rate / Step / lag;
            return 0;
        }

        bool Peak(int lag) => correlations[lag] > correlations[lag - 1] &&
                              correlations[lag] >= correlations[lag + 1];
    }
}
