using System.Collections.Generic;
using Firecrest.Systems.FaceCue;
using UnityEngine;

namespace Bnu.GuideAI
{
    internal sealed class GuideBrowFusion
    {
        const int Rate = GuideReply.SampleRate;
        const int SourceId = 0x47424655;
        const float ReleaseTime = .39f;
        static readonly string[] Shapes =
        {
            "Brow_Lateral_L", "Brow_Lateral_R", "Brow_Down_L", "Brow_Down_R",
            "Brow_Raise_In_L", "Brow_Raise_In_R", "Brow_Raise_Outer_L", "Brow_Raise_Outer_R"
        };

        // Four axes: gather, press, raise inner, raise outer. Keep the underlying
        // motion separate from the extra contraction so it cannot feed back.
        sealed class Profile
        {
            public Vector4 Rest, Emotion, Center, Voice, Accent, Limit;
            public float Gaze;
        }

        static readonly Profile Welcome = new()
        {
            Rest = new(2, 0, 1, 2), Emotion = new(.45f, .28f, .65f, .68f),
            Center = new(7, 3, 1, 4), Voice = new(.52f, .32f, .69f, .62f),
            Gaze = .22f, Accent = new(10, 6, 22, 21), Limit = new(16, 10, 30, 38)
        };
        static readonly Profile Explain = new()
        {
            Rest = new(6, 2, 1, 4), Emotion = new(.53f, .36f, .48f, .42f),
            Center = new(7, 3, 1, 4), Voice = new(.80f, .74f, .77f, .81f),
            Gaze = .25f, Accent = new(31, 24, 24, 23), Limit = new(45, 32, 31, 39)
        };
        static readonly Profile Solemn = new()
        {
            Rest = new(4, 1, 1, 0), Emotion = new(.42f, .34f, .52f, .35f),
            Center = new(15, 6, 4, 0), Voice = new(.81f, .69f, .78f, .70f),
            Gaze = .17f, Accent = new(40, 31, 18, 12), Limit = new(61, 45, 24, 18)
        };
        static readonly Profile Question = new()
        {
            Rest = Vector4.zero, Emotion = new(.21f, .16f, .81f, .77f),
            Center = new(7, 3, 1, 4), Voice = new(.30f, .19f, .50f, .50f),
            Gaze = .15f, Accent = new(11, 7, 25, 21), Limit = new(18, 12, 40, 44)
        };
        static readonly Vector4 Asymmetry = new(.05f, .075f, -.071f, .106f);
        static readonly Vector4 AttackTime = new(.095f, .129f, .098f, .114f);
        static readonly Vector4 ReturnTime = new(.154f, .131f, .145f, .163f);
        static readonly Vector4 AttackSpeed = new(171, 140, 146, 157);
        static readonly Vector4 ReturnSpeed = new(159, 139, 141, 148);

        struct Accent
        {
            float value, hold;
            public float Follow(float target, float dt, bool quiet, bool start, float rise, float stay)
            {
                if (start) return value = target;
                if (quiet) hold = 0;
                bool rising = target > value;
                if (rising) hold = stay * Ramp(.17f, .73f, target);
                else hold = Mathf.Max(0, hold - dt);
                float tau = rising ? rise : quiet ? .079f : hold > 0f ? .44f : .135f;
                value = Mathf.Lerp(value, target, 1f - Mathf.Exp(-dt / tau));
                return value;
            }
        }

        readonly FaceCueResolver resolver;
        readonly EmotionDriver emotions;
        readonly EyesDriver eyes;
        readonly List<(SkinnedMeshRenderer mesh, int index, int channel)> bindings = new();
        readonly long[] keys = new long[8];
        readonly float[] pose = new float[8], eye = new float[8];
        readonly float[] basis = new float[8], gaze = new float[8];
        readonly float[] soft = new float[8], motion = new float[8];
        readonly float[] output = new float[8], velocity = new float[8];
        readonly GuideBrowProsody voice = new();
        readonly GuideBrowDetail detail;
        Accent squeeze, lift;
        Vector2 gathered, pressed;
        Vector4 extra, correction, detailWeights;
        GuideReply reply;
        Profile style;
        int lastSample, firstSample;
        float release, pendingTime;

        internal void Dispose() => detail?.Dispose();

        internal GuideBrowFusion(FaceCueResolver resolver, EmotionDriver emotions, EyesDriver eyes)
        {
            this.resolver = resolver;
            this.emotions = emotions;
            this.eyes = eyes;
            if (!resolver) return;

            // The CC5 face and its two lash meshes have the same named channels.
            // Sample the face once, then send the identical result to all three.
            SkinnedMeshRenderer face = null;
            foreach (var mesh in resolver.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (!mesh.sharedMesh) continue;
                int first = bindings.Count;
                for (int i = 0; i < Shapes.Length; i++)
                {
                    int index = mesh.sharedMesh.GetBlendShapeIndex(Shapes[i]);
                    if (index >= 0) bindings.Add((mesh, index, i));
                }
                if (bindings.Count - first != Shapes.Length || (face && mesh.name != "CC_Base_Body")) continue;
                face = mesh;
                for (int i = 0; i < keys.Length; i++)
                    keys[i] = GuideBrowInputs.Key(mesh, bindings[first + i].index);
            }
            if (!face) bindings.Clear();
            else detail = new GuideBrowDetail(face);
        }

        // OnPostApply is the safe main-thread snapshot, even with threaded FaceCue solves.
        // Update consumes the last complete inputs. Never feed our own resolved output back in.
        internal void Capture(FaceCueCharacter character)
        {
            if (bindings.Count != 0) GuideBrowInputs.Read(emotions, eyes, keys, pose, eye);
        }

        internal void Reset()
        {
            reply = null;
            style = null;
            detail?.Apply(Vector4.zero);
            release = 0f;
            System.Array.Clear(pose, 0, pose.Length);
            System.Array.Clear(eye, 0, eye.Length);
        }

        internal void Tick(GuideReply playing, int sample, GuideExpression tone, bool stalled, float dt)
        {
            if (bindings.Count == 0) return;
            if (!resolver || !resolver.isActiveAndEnabled)
            {
                Reset();
                return;
            }
            if (stalled && reply != null)
            {
                Push();
                return;
            }
            if (playing == null)
            {
                if (style == null) return;
                reply = null;
                release += dt;
                if (release >= ReleaseTime || tone == GuideExpression.Listen || tone == GuideExpression.Think)
                {
                    style = null;
                    detail?.Apply(Vector4.zero);
                    return;
                }
                Push(Ramp(0f, ReleaseTime, release));
                return;
            }

            bool restart = playing != reply || sample < lastSample || sample - lastSample > Rate / 4;
            if (restart)
            {
                // Starting at a checkpoint must not rescan the preceding narration.
                reply = playing;
                firstSample = sample;
                release = pendingTime = 0f;
                voice.Reset(sample);
                squeeze = lift = default;
                gathered = pressed = Vector2.zero;
                extra = correction = detailWeights = Vector4.zero;
                for (int i = 0; i < output.Length; i++)
                {
                    basis[i] = gaze[i] = velocity[i] = 0f;
                    if (style == null) motion[i] = output[i] = 0f;
                }
                style = null;
            }
            // A DSP block can span more than one headset frame. Account for those
            // frames on the next advance without retriggering a held sample.
            pendingTime += dt;
            if (restart || sample != lastSample)
            {
                lastSample = sample;
                voice.Follow(playing, sample, tone);
                Fuse(tone, (sample - firstSample) / (float)Rate, Mathf.Clamp(pendingTime, .001f, .10f));
                pendingTime = 0f;
            }
            Push();
        }

        static float Ramp(float a, float b, float value) =>
            Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(a, b, value));

        // Convert the approved 30 fps response constants to the actual frame interval.
        static float Response(float alpha, float dt) => 1f - Mathf.Pow(1f - alpha, dt * 30f);

        void Fuse(GuideExpression tone, float time, float dt)
        {
            var next = tone switch
            {
                GuideExpression.Solemn => Solemn,
                GuideExpression.Question => Question,
                GuideExpression.Welcome or GuideExpression.Guide => Welcome,
                _ => Explain
            };
            if (style != next)
            {
                style = next;
                System.Array.Clear(soft, 0, soft.Length);
            }

            float relax = Ramp(.10f, .28f, voice.Silence);
            float voiceRate = Response(.41f, dt), poseRate = Response(.28f, dt), gazeRate = Response(.20f, dt);
            for (int i = 0; i < soft.Length; i++)
            {
                int k = i / 2;
                float aim = voice.Targets[i] - style.Center[k];
                if (k == 1) aim = Mathf.Max(aim, .60f * (voice.Targets[i - 2] - style.Center.x));
                if (style == Question && k >= 2)
                    aim = .44f * aim + (voice.QuestionLift - .74f) * (k == 2 ? 13 : 19);
                float pause = style == Solemn && k < 2 ? (k == 0 ? -7f : -4f) :
                    style == Question && k >= 2 ? -2.4f : 0f;
                float delta = Mathf.Lerp(aim * style.Voice[k], pause, relax);
                soft[i] = Mathf.Lerp(soft[i], delta, voiceRate);
                basis[i] = Mathf.Lerp(basis[i], style.Rest[k] + style.Emotion[k] * pose[i], poseRate);
                gaze[i] = Mathf.Lerp(gaze[i], Mathf.Min(3.2f, eye[i] * style.Gaze), gazeRate);
            }
            MoveBrows(time, dt);
            Contract(dt);
        }

        static float SoftLimit(float value, float cap, float rim) =>
            value <= cap - rim ? value : cap - rim * Mathf.Exp(-(value - cap + rim) / rim);

        void MoveBrows(float time, float dt)
        {
            bool quiet = voice.Silence > .085f;
            float rest = Ramp(.055f, .22f, voice.Silence);
            float s = .66f * voice.Focus + .34f * voice.Press;
            float h = .74f * voice.Open + .26f * voice.Concern;
            float stress = Mathf.Clamp01(.86f * Ramp(.13f, .87f, s) + .16f * s) * (1f - rest);
            float high = Mathf.Clamp01(.88f * Ramp(.09f, .64f, h) + .17f * h) * (1f - rest);
            float furrow = squeeze.Follow(stress, dt, quiet, time == 0, .045f, .12f) * (1f - .65f * high);
            float raise = lift.Follow(high, dt, quiet, time == 0, .042f, .135f) * (1f - .86f * stress);
            float press = .72f * furrow + .28f * Ramp(.05f, .8f, voice.Press) * (1f - rest);
            float pause = 1f - (style == Solemn ? .69f : style == Question ? .78f : .84f) * rest;
            float entry = Ramp(0f, .16f, time);
            var drive = new Vector4(furrow, press, raise, raise);
            var opposing = new Vector4(.66f * raise, .92f * raise, .90f * furrow, .72f * furrow);

            for (int i = 0; i < motion.Length; i++)
            {
                int k = i / 2, side = i % 2;
                float cap = style.Limit[k];
                float poseWeight = basis[i] * (style == Solemn && k < 2 ? .88f : style == Question && k >= 2 ? 1.08f : 1f);
                float room = 1f - (k >= 2 ? .30f : .21f) * Ramp(.2f, .75f, poseWeight / cap);
                float accent = style.Accent[k] * drive[k] * (1f + Asymmetry[k] * (side == 0 ? 1 : -1)) * room;
                float target = (poseWeight + soft[i] * (k < 2 ? .20f : .33f)) * pause + accent + gaze[i];
                target = Mathf.Max(0f, SoftLimit(target * (1f - opposing[k]), cap, cap * .18f)) * entry;

                bool rising = target > motion[i];
                float tau = (rising ? AttackTime[k] : ReturnTime[k]) + side * .012f;
                if (quiet && !rising) tau *= .86f;
                float speed = rising ? AttackSpeed[k] : ReturnSpeed[k];
                float next = Mathf.SmoothDamp(motion[i], target, ref velocity[i], tau, speed * 1.24f, dt);
                output[i] = motion[i] = Mathf.Max(0f, Mathf.MoveTowards(motion[i], next, speed * dt));
            }
        }

        // Apply the extra contraction only to the two gather and two press
        // channels. The four raise channels always keep their original motion.
        void Contract(float dt)
        {
            bool grave = style == Solemn, light = style == Welcome || style == Question;
            float inner = .5f * (motion[4] + motion[5]), outer = .5f * (motion[6] + motion[7]);
            float raised = Mathf.Max(inner, .64f * outer);
            float protect = 1f - Ramp(3.4f, 13f, raised);
            float gate = 1f - Ramp(5.2f, 14f, raised);
            float strength = 1f - Ramp(8f, 17f, Mathf.Max(inner, .52f * outer));
            float still = Ramp(.075f, .255f, voice.Silence);
            float stress = Ramp(.15f, .82f, .63f * voice.Focus + .37f * voice.Press);
            // Smooth only the additional motion, using elapsed playback time.
            // A live stream may not have the next four frames of the offline filter.
            float smoothing = Response(.57f, dt);
            for (int side = 0; side < 2; side++)
            {
                int lower = side + 2;
                float inward = motion[side], down = motion[lower];
                float effort = grave ? .57f * Ramp(17, 54, inward) + .43f * Ramp(8, 39, down) :
                    light ? .44f * Ramp(6, 14, inward) + .56f * Ramp(2, 8, down) :
                    .60f * Ramp(9, 40, inward) + .40f * Ramp(3.5f, 27, down);
                float pull = (.84f * effort + .16f * stress) * (1f - still * (1f - Ramp(9, 34, inward))) * protect;
                float rate = pull > gathered[side] ? .62f : still > .25f ? .40f : .31f;
                gathered[side] = Mathf.Lerp(gathered[side], pull, Response(rate, dt));
                float push = .68f * gathered[side] + .32f * Ramp(.04f, .74f, voice.Press) * (1f - .75f * still) * protect;
                pressed[side] = Mathf.Lerp(pressed[side], push, Response(push > pressed[side] ? .405f : .36f, dt));

                float relax = still * (1f - Ramp(10, 34, inward));
                float horizontal = gathered[side] * gate * (1f - relax);
                float vertical = pressed[side] * gate * (1f - relax);
                float balance = side == 0 ? .98f : 1f;
                float x = inward * (1f - .65f * relax * gate) + (grave ? 43 : light ? 18 : 53) * horizontal * balance;
                float z = down * (1f - .69f * relax * gate) + (grave ? 33 : light ? 11 : 36) * vertical * balance;
                extra[side] = Mathf.Lerp(extra[side], SoftLimit(x, 100, 8) - inward, smoothing);
                extra[lower] = Mathf.Lerp(extra[lower], SoftLimit(z, 78, 6) - down, smoothing);
                output[side] = Mathf.Clamp(inward + strength * extra[side], 0f, 100f);
                output[lower] = Mathf.Clamp(down + strength * extra[lower], 0f, 78f);
                float scale = light ? .42f : 1f;
                correction[side] = Mathf.Lerp(correction[side], horizontal * scale, smoothing);
                correction[lower] = Mathf.Lerp(correction[lower], vertical * scale, smoothing);
            }
            detailWeights = correction * strength;
        }

        void Push(float fade = 0f)
        {
            detail?.Apply(detailWeights * (1f - fade));
            foreach (var (mesh, index, i) in bindings)
            {
                if (!mesh) continue;
                float weight = output[i];
                if (fade > 0f)
                {
                    // Return to the guide's native emotion + 25% eye coupling before relinquishing ownership.
                    float native = Mathf.Clamp(pose[i] + .25f * eye[i], 0f, Mathf.Max(style.Limit[i / 2], weight));
                    weight = Mathf.Lerp(weight, native, fade);
                }
                resolver.PushBlendshape(mesh, index, weight, BlendshapePushMode.TakeOver, SourceId);
            }
        }
    }
}
