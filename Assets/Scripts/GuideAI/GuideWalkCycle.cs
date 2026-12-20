using System;
using UnityEngine;

namespace Bnu.GuideAI
{
    // The position samples are the imported Humanoid RootT.z curve, relative to
    // the first sample. Time and travel always advance on the same clock.
    [Serializable]
    public sealed class GuideWalkSection
    {
        public AnimationClip clip;
        public float[] travel;
        public bool Valid(int frames) => clip && clip.humanMotion && travel != null &&
            travel.Length == frames && Mathf.Abs(clip.frameRate - 30) < .001f &&
            Mathf.Abs(clip.length * clip.frameRate - frames + 1) < .001f && Length > 0;
        public float Length => travel[travel.Length - 1];
        public float At(float frame)
        {
            int i = Mathf.Clamp((int)frame, 0, travel.Length - 2);
            return Mathf.Lerp(travel[i], travel[i + 1], frame - i);
        }
    }

    internal sealed class GuideWalkCycle
    {
        public enum Part { Start, Loop, StopLeft, StopRight }
        public const float First = 14, Step = 15, Close = 28;
        readonly GuideWalkSection start, loop, left, right;
        readonly float scale;
        public Part Current { get; private set; }
        public float Frame { get; private set; }
        public float Stride { get; private set; }
        public bool Stopping => Current == Part.StopLeft || Current == Part.StopRight;
        public bool Complete => Stopping && Frame >= Section.travel.Length - 1;
        public bool LeftSupport => Current == Part.Start ? Frame < First || Frame >= First + Step :
            Current == Part.Loop ? Frame < Step : (Current == Part.StopLeft) == (Frame < Step);
        public float Phase => Frame / (Section.travel.Length - 1);
        public bool ShortEntry { get; private set; }
        GuideWalkSection Section => Current == Part.Start ? start : Current == Part.Loop ? loop :
            Current == Part.StopLeft ? left : right;
        int steps;
        bool halfStart, closeOnly, replan;
        float boundary, extensionAge;

        public GuideWalkCycle(GuideWalkSection start, GuideWalkSection loop, GuideWalkSection left,
            GuideWalkSection right, float scale)
        {
            this.start = start;
            this.loop = loop;
            this.left = left;
            this.right = right;
            this.scale = scale;
        }

        // Half-strides give a choice of support foot. Compare real distances
        // including the appropriate ending, not rounded full gait cycles.
        float FromContact(bool onLeft, int count)
        {
            float length = count / 2 * loop.Length;
            if ((count & 1) != 0)
            {
                length += onLeft ? loop.At(Step) : loop.Length - loop.At(Step);
                onLeft = !onLeft;
            }
            return length + (onLeft ? left : right).Length;
        }

        void Plan(float distance, bool onLeft, bool beginning)
        {
            float prefix = beginning ? start.Length : 0;
            float goal = distance / scale;
            int estimate = Mathf.Max(0, Mathf.RoundToInt((goal - prefix - left.Length) * 2 / loop.Length));
            steps = estimate;
            float best = prefix + FromContact(onLeft, estimate);
            for (int i = Mathf.Max(0, estimate - 1); i <= estimate + 1; i++)
            {
                float candidate = prefix + FromContact(onLeft, i);
                if (Mathf.Abs(goal / candidate - 1) >= Mathf.Abs(goal / best - 1)) continue;
                steps = i;
                best = candidate;
            }
            halfStart = closeOnly = false;
            if (beginning)
            {
                // For a short approach leave the start on the first right
                // contact. For a single step use only the left foot's return.
                float shorter = start.At(First) + right.Length;
                float shortest = start.At(First) + left.Length - left.At(Step);
                if (Mathf.Abs(goal / shorter - 1) < Mathf.Abs(goal / best - 1))
                { best = shorter; halfStart = true; steps = 0; }
                if (Mathf.Abs(goal / shortest - 1) < Mathf.Abs(goal / best - 1))
                { best = shortest; halfStart = closeOnly = true; steps = 0; }
            }
            Stride = goal / best;
        }

        public void Begin(float distance)
        {
            Plan(distance, true, true);
            Current = Part.Start;
            Frame = 0;
            ShortEntry = replan = false;
            extensionAge = float.PositiveInfinity;
            boundary = halfStart ? First : First + Step;
        }

        // Don't interrupt a closing foot once the transfer of weight has begun.
        public bool CanExtend => !Stopping || Frame < 5;
        public void Extend()
        {
            if (Stopping)
            {
                Frame += Current == Part.StopLeft ? 0 : Step;
                Current = Part.Loop;
                boundary = Frame < Step ? Step : 2 * Step;
                steps = 1;
                ShortEntry = false;
            }
            extensionAge = 0;
            replan = true;
        }

        public float Advance(float seconds, float remaining)
        {
            extensionAge += seconds;
            float frames = seconds * start.clip.frameRate;
            float distance = 0;
            while (frames > 0 && !Complete)
            {
                float next = Mathf.Min(boundary, Frame + frames);
                distance += (Section.At(next) - Section.At(Frame)) * scale * Stride;
                frames -= next - Frame;
                Frame = next;
                if (Frame < boundary || Stopping) break;

                bool fromStart = Current == Part.Start;
                bool onLeft = fromStart ? !halfStart : boundary == 2 * Step;
                if (!fromStart) steps--;
                if (replan)
                {
                    float road = Mathf.Max(0, remaining - distance);
                    Plan(road, onLeft, false);
                    // The visitor is still receding. Keep one measured step in
                    // the loop and leave space for a stop if the next update
                    // never comes. Avoid toggling Loop/Stop on every contact.
                    replan = extensionAge < .32f && road > .52f;
                    if (replan)
                    {
                        float stepLength = scale * (onLeft ? loop.At(Step) : loop.Length - loop.At(Step));
                        float reserve = Mathf.Min(.60f, road * .52f);
                        float reach = Mathf.Clamp((road - reserve) / stepLength, .34f, 1f);
                        Stride = reach;
                        steps = 1;
                    }
                }
                if (steps > 0)
                {
                    Current = Part.Loop;
                    Frame = onLeft ? 0 : Step;
                    boundary = Frame + Step;
                }
                else
                {
                    ShortEntry = fromStart && !onLeft;
                    Current = onLeft || closeOnly ? Part.StopLeft : Part.StopRight;
                    Frame = closeOnly ? Step : 0;
                    boundary = Section.travel.Length - 1;
                }
            }
            return distance;
        }
    }
}
