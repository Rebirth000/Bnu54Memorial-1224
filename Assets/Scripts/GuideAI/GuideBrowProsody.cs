using Firecrest.Systems.FaceCue;
using UnityEngine;

namespace Bnu.GuideAI
{
    // Analysis runs on the reply's sample clock. The gesture and cheek accents
    // keep their original detector in GuideVoiceBrows.
    internal sealed class GuideBrowProsody
    {
        const int Rate = GuideReply.SampleRate;
        const int Hop = Rate / 50;
        readonly float[] window = new float[3 * Hop];
        readonly float[] diff = new float[512], cmnd = new float[512];
        int cursor;
        float usual, floorDb, low, high, loud, talk, deep, drop, atHigh;
        float habitual, wide, press, concentrate, open, concern, energy, swell, edge, rest;

        internal readonly float[] Targets = new float[8];
        internal float Focus => concentrate;
        internal float Press => press;
        internal float Open => open;
        internal float Concern => concern;
        internal float QuestionLift { get; private set; }
        internal float Silence { get; private set; }

        internal void Reset(int sample)
        {
            cursor = sample;
            usual = 157f;
            floorDb = -24f;
            low = high = loud = talk = deep = drop = atHigh = 0f;
            habitual = wide = press = concentrate = open = concern = energy = swell = edge = rest = 0f;
            QuestionLift = Silence = 0f;
            System.Array.Clear(Targets, 0, Targets.Length);
        }

        internal void Follow(GuideReply reply, int played, GuideExpression tone)
        {
            // A live reply may have minutes of unfilled capacity and can replace its array.
            int tail = Mathf.Min(reply.SampleCount, played + 8 * Hop);
            byte[] pcm = reply.Pcm;
            while (cursor + window.Length <= tail)
            {
                for (int j = 0, pos = cursor * 2; j < window.Length; j++, pos += 2)
                    window[j] = (short)(pcm[pos] | pcm[pos + 1] << 8) / 32768f;
                cursor += Hop;
                float hz = GuideBrowInputs.Analyse24k(window, diff, cmnd, out float db);
                Analyse(tone, hz, db);
            }
        }

        static float Ease(float value, float aim, float seconds) =>
            Mathf.Lerp(value, aim, 1f - Mathf.Exp(-.02f / seconds));

        static float Ramp(float a, float b, float x) =>
            Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(a, b, x));

        void Analyse(GuideExpression tone, float hz, float db)
        {
            Silence = db < -39f ? Silence + .02f : 0f;
            float voiced = Ramp(-40, -26, db);
            if (db > -34f) floorDb = Ease(floorDb, Mathf.Clamp(db, -32, -16), 2.2f);
            float gain = Ramp(floorDb - 2, floorDb + 6, db);
            if (hz > 0 && db > -35f) usual = Ease(usual, Mathf.Clamp(hz, usual * .74f, usual * 1.31f), 1.65f);
            float semis = hz > 0 ? 12f * Mathf.Log(hz / usual, 2f) : 0;
            float confidence = Ramp(-37, -25, db);
            float bass = Ramp(1f, 6f, -semis) * (.63f + .37f * confidence);
            float treble = Ramp(1f, 4.8f, semis) * confidence;
            low = Mathf.Max(bass, Mathf.MoveTowards(low, 0f, treble > .3f ? .22f : .042f));
            deep = Mathf.Max(Ramp(4.6f, 7.4f, -semis), Mathf.MoveTowards(deep, 0, .031f));
            high = Mathf.Max(treble, Mathf.MoveTowards(high, 0, bass > .25f ? .18f : .05f));
            loud = Mathf.Max(gain, Mathf.MoveTowards(loud, 0, .095f));
            talk = Ease(talk, voiced, talk < voiced ? .12f : .24f);
            energy = Ease(energy, loud, loud > energy ? .085f : .19f);
            atHigh = Ease(atHigh, high, high > atHigh ? .07f : .39f);

            // A pitch fall with energy pulls the brows in first, then down.
            drop = Mathf.Max(low * (.48f + .52f * atHigh), Mathf.MoveTowards(drop, 0, .053f));
            float contrast = Mathf.Max(low * .66f + .48f * deep, drop);
            float mass = contrast * (.32f + .68f * loud) + deep * loud * .76f;
            swell = Mathf.Max(Mathf.Clamp01(mass), Mathf.MoveTowards(swell, 0, high > .4f ? .11f : .035f));
            float stress = Mathf.Clamp01((swell * .83f + .17f * mass) * 1.15f);
            float relax = Ramp(.04f, .22f, Silence);
            if (relax > .01f) stress *= 1f - relax;
            float lift = high * (.55f + .45f * loud) * (1f - stress);
            concentrate = Ease(concentrate, stress, stress > concentrate ? .092f : .26f);
            press = Ease(press, Mathf.Max(0, stress - .04f) * Ramp(.19f, .59f, concentrate),
                stress > press ? .139f : .093f);
            open = Ease(open, lift, lift > open ? .09f : .23f);
            concern = Ease(concern, Mathf.Max(.75f * lift, high * energy) * (1f - concentrate), .16f);
            edge = Ease(edge, loud * (1f - low) * (1f - high), .18f);
            rest = Ease(rest, relax, relax > rest ? .19f : .13f);
            habitual = Ease(habitual, concentrate, concentrate > habitual ? .47f : .93f);
            wide = Ease(wide, energy, .2f);
            QuestionLift = Ease(QuestionLift, .51f + .43f * energy + .22f * open, .18f);

            float scale = 1f - .31f * Ramp(.28f, .63f, habitual) * (1f - .75f * deep);
            bool grave = tone == GuideExpression.Solemn;
            bool warm = tone == GuideExpression.Guide || tone == GuideExpression.Welcome;
            for (int side = 0; side < 2; side++)
            {
                float d = side == 0 ? 1f : -1f;
                float inward = (grave ? 9 : 4) + talk * (grave ? 7 : 3) + edge * 8f - 5f * open
                    + (grave ? 46 : warm ? 9 : 28) * concentrate * scale * (1 + d * .058f);
                float down = (grave ? 4 : 1) + talk * 2f + edge * 5f
                    + press * (grave ? 39 : warm ? 5 : 22) * (1 + d * .09f);
                float inner = (grave ? 2 : 1) + (grave ? 7f : 1f) * wide * (1 - concentrate) * (1 - press)
                    + concern * (grave ? 20 : 12) * (1 - d * .12f);
                float outer = (grave ? 0 : 4) + (grave ? 16 : 18) * open * (1 + d * .28f)
                    + (grave ? 1.9f : 4) * edge;
                Targets[side] = Mathf.Clamp(inward * (1 - .73f * rest), 0, 56);
                Targets[2 + side] = Mathf.Clamp(down * (1 - .8f * rest), 0, 39);
                Targets[4 + side] = Mathf.Clamp(inner * (1 - .78f * press) * (1 - .75f * rest), 0, 19);
                Targets[6 + side] = Mathf.Clamp(outer * (1 - .7f * press) * (1 - .8f * rest), 0, 26);
            }
        }
    }
}
