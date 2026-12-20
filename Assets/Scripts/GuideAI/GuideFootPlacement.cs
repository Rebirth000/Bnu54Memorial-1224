using UnityEngine;

namespace Bnu.GuideAI
{
    // Post-animation correction for the guide's walk and planted turns. World-space holds survive
    // NavMesh motion, changes to stride length and a crossfade at any walk phase.
    internal sealed class GuideFootPlacement
    {
        readonly Animator animator;
        readonly Transform root, hips;
        readonly Leg left, right;
        readonly float floorOffset;
        Leg support;
        Vector3 finishPoint;
        float elapsed, landingTime, closingTime, plantedHeight, visualStride;
        bool settling, applied;
        Vector3 originalHips;
        public bool Settling => settling;

        public GuideFootPlacement(Animator animator)
        {
            this.animator = animator;
            root = animator.transform;
            hips = animator.GetBoneTransform(HumanBodyBones.Hips);
            left = new Leg(animator, HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg,
                HumanBodyBones.LeftFoot, HumanBodyBones.LeftToes);
            right = new Leg(animator, HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg,
                HumanBodyBones.RightFoot, HumanBodyBones.RightToes);
            // The road colliders share a plane. Keep the NavMesh origin and route heights intact.
            if (Physics.Raycast(root.position + Vector3.up * .08f, Vector3.down, out var hit,
                    .20f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
                hit.normal.y > .95f && !hit.transform.IsChildOf(root))
                floorOffset = hit.point.y - root.position.y;
        }

        public void Restore()
        {
            if (!applied) return;
            hips.localPosition = originalHips;
            left.Restore();
            right.Restore();
            applied = false;
        }

        public void Apply(GuideWalkCycle gait, bool walking, bool turning, Vector3 end)
        {
            originalHips = hips.localPosition;
            left.Capture();
            right.Capture();
            applied = true;
            var ground = root.position + Vector3.up * floorOffset;
            hips.position += Vector3.up * floorOffset;
            if (turning || (!walking && support == null))
            {
                Reset();
                return;
            }

            // Only an immediate cancellation has no road left for an authored
            // stop. Keep the weight-bearing foot still while the free foot lands.
            if (!walking)
            {
                Settle(ground, root.position);
                return;
            }

            if (settling) Reset();
            float stride = gait.Stride;
            visualStride = support == null ? stride :
                Mathf.Lerp(visualStride, stride, 1 - Mathf.Exp(-Time.deltaTime * 12));
            stride = visualStride;
            float frame = gait.Frame;
            bool start = gait.Current == GuideWalkCycle.Part.Start;
            bool first = start && frame < GuideWalkCycle.First;
            bool closing = gait.Stopping && frame >= GuideWalkCycle.Step;
            Leg stance = gait.LeftSupport ? left : right;
            float ageFrames = first ? frame : start ? frame - GuideWalkCycle.First :
                frame >= GuideWalkCycle.Step ? frame - GuideWalkCycle.Step : frame;
            float age = ageFrames / 30f;
            float remaining = ((first ? GuideWalkCycle.First : closing ?
                GuideWalkCycle.Close - GuideWalkCycle.Step : GuideWalkCycle.Step) - ageFrames) / 30f;
            if (support != stance)
            {
                if (support != null) support.Release();
                else { left.ResetReach(); right.ResetReach(); }
                support = stance;
                support.Plant(root, stride, first);
            }
            var free = Other;
            float hold = Mathf.SmoothStep(0, 1, remaining / (first ? .075f : .057f));
            if (!first) hold = Mathf.SmoothStep(hold, 1, (1 - stride) / .1f);
            if (closing) hold = 0;
            support.Follow(root, stride, hold, 1);
            free.Follow(root, stride, 0, Mathf.SmoothStep(0, 1, age / .105f));
            if (gait.Stopping)
            {
                Leg last = gait.Current == GuideWalkCycle.Part.StopLeft ? left : right;
                Leg lead = last == left ? right : left;
                lead.Finish(root, end, (frame - GuideWalkCycle.Step + 3) / 3);
                last.Finish(root, end, (frame - GuideWalkCycle.Close + 3) / 3);
            }

            float clearance = Mathf.SmoothStep(0, 1, remaining / .075f) *
                              Mathf.SmoothStep(0, 1, (age + (first ? 0 : .01f)) / .08f);
            float toeGap = closing ? .004f : .009f;
            free.ClearToe(root, support.Bottom + toeGap * clearance, clearance);
            float offset = ground.y - Mathf.Min(left.Bottom, right.Bottom);
            // Navigation clips retain the source Y curve. Allow sub-millimetre
            // sole flex and correct only residual contact/stride error.
            if (Mathf.Abs(offset) > .00065f)
                hips.position += Vector3.up * Mathf.Clamp(offset, -.018f, .018f);
            plantedHeight = hips.position.y - ground.y;
            left.Remember();
            right.Remember();
        }


        // The authored closing step has already placed both feet. Even if a
        // long frame skips the last samples, don't schedule another pair.
        public void CompleteWalk() => Reset();

        void Reset()
        {
            support = null;
            settling = false;
            plantedHeight = 0;
        }

        Leg Other => support == left ? right : left;

        // Normalised lift / land times measured on each 91-frame source. The two
        // pairs of steps overlap the torso turn, with both feet planted between steps.
        static readonly Vector4 LeftLead = new Vector4(.08889f, .27222f, .47778f, .66222f);
        static readonly Vector4 LeftFollow = new Vector4(.28000f, .46889f, .67444f, .85111f);
        static readonly Vector4 RightLead = new Vector4(.09314f, .27366f, .47109f, .66444f);
        static readonly Vector4 RightFollow = new Vector4(.28084f, .46202f, .67720f, .85480f);

        // Turn clips are played in place. Hold only the contact windows in
        // world space. Do not feed common ankle error back into the pelvis.
        public void PlaceTurn(Quaternion start, float angle, float phase, bool half)
        {
            bool toLeft = angle < 0;
            var lead = toLeft ? left : right;
            var follow = toLeft ? right : left;
            var ground = root.position + Vector3.up * floorOffset;
            float scale = Mathf.Abs(root.lossyScale.y);
            var first = toLeft ? LeftLead : RightLead;
            var second = toLeft ? LeftFollow : RightFollow;
            // Nominal turns already contain their support and swing poses.
            // Only retarget the difference to the requested navigation angle.
            float mismatch = Mathf.Abs(Mathf.Abs(angle) - (half ? 180 : 90));
            float adapt = Mathf.SmoothStep(0, 1, (mismatch - .25f) / 2f);
            lead.Contact(ground, start, angle, phase, scale, true, half, first, adapt);
            follow.Contact(ground, start, angle, phase, scale, false, half, second, adapt);
            float drop = Mathf.Min(.012f, Mathf.Max(left.Drop(), right.Drop()));
            if (drop < .00065f) drop = 0;
            hips.position -= Vector3.up * drop;
            left.SolveContact(root.forward);
            right.SolveContact(root.forward);
        }

        void Settle(Vector3 ground, Vector3 end)
        {
            end.y = ground.y;
            if (!settling || (finishPoint - end).sqrMagnitude > .0001f)
            {
                if (settling)
                {
                    if (elapsed >= landingTime) support = Other;
                    left.ResumeStep();
                    right.ResumeStep();
                }
                support.GroundStart(ground.y);
                settling = true;
                finishPoint = end;
                elapsed = 0;
                landingTime = Other.StepTime(end, root.rotation, .11f, .30f);
                closingTime = support.StepTime(end, root.rotation, .14f, .34f);
            }

            elapsed += Time.deltaTime;
            var landing = Other.Rest(finishPoint, root.rotation);
            var closing = support.Rest(finishPoint, root.rotation);
            float u = (elapsed - landingTime) / closingTime;
            if (u >= 1 && !animator.IsInTransition(0))
            {
                Reset();
                return;
            }
            Other.Step(landing, elapsed / landingTime, root.rotation, ground.y);
            if (u <= 0) support.Roll(root);
            else
            {
                if (elapsed - Time.deltaTime <= landingTime)
                {
                    support.Roll(root);
                    support.ResumeStep();
                }
                support.Step(closing, u, root.rotation, ground.y, fromRoll: true);
            }
            // A mid-stride cancellation can start with the walk's Humanoid
            // reference height several centimetres below the grounded pose.
            // Retain that pose, then recover idle height as weight transfers.
            float weight = Mathf.SmoothStep(0, 1, elapsed / (landingTime + closingTime));
            float height = Mathf.Lerp(ground.y + plantedHeight, hips.position.y, weight);
            hips.position += Vector3.up * (height - hips.position.y);
            hips.position -= Vector3.up * Mathf.Max(left.Drop(), right.Drop());
            left.Solve(root.forward);
            right.Solve(root.forward);
        }

        sealed class Leg
        {
            readonly Transform thigh, shin, toes;
            public readonly Transform Foot;
            readonly Vector3 rest;
            readonly Quaternion flat, toeRest;
            readonly Vector3 heel, ball, tip;
            Vector3 plant, start;
            float previousReach, releaseReach, startHeight, midTurnAngle;
            float upper, lower;
            Quaternion hipRotation, kneeRotation, footRotation, toeRotation;
            Quaternion targetRotation, targetToe, startRotation, startToe;
            Vector3 Target;

            public Leg(Animator animator, HumanBodyBones hip, HumanBodyBones knee, HumanBodyBones ankle, HumanBodyBones toe)
            {
                thigh = animator.GetBoneTransform(hip);
                shin = animator.GetBoneTransform(knee);
                Foot = animator.GetBoneTransform(ankle);
                toes = animator.GetBoneTransform(toe);
                Transform root = animator.transform;
                rest = Quaternion.Inverse(root.rotation) * (Foot.position - root.position);
                flat = Quaternion.Inverse(root.rotation) * Foot.rotation;
                // Rest-space sole samples for the guide's canvas shoes.
                Vector3 sole = Foot.position - Vector3.up * rest.y;
                heel = Foot.InverseTransformPoint(sole - root.forward * .044f + Vector3.up * .001f);
                ball = Foot.InverseTransformPoint(sole + root.forward * .156f);
                tip = (toes ? toes : Foot).InverseTransformPoint(sole + root.forward * .265f + Vector3.up * .005f);
                toeRest = toes ? toes.localRotation : Quaternion.identity;
            }

            public void Capture()
            {
                upper = Vector3.Distance(thigh.position, shin.position);
                lower = Vector3.Distance(shin.position, Foot.position);
                hipRotation = thigh.localRotation;
                kneeRotation = shin.localRotation;
                footRotation = Foot.localRotation;
                if (toes) toeRotation = toes.localRotation;
            }

            public void Restore()
            {
                thigh.localRotation = hipRotation;
                shin.localRotation = kneeRotation;
                Foot.localRotation = footRotation;
                if (toes) toes.localRotation = toeRotation;
            }

            public Vector3 Rest(Vector3 ground, Quaternion facing) => ground + facing * rest;

            public void Contact(Vector3 ground, Quaternion facing, float angle,
                float phase, float scale, bool lead, bool half, Vector4 times, float adapt)
            {
                Vector3 from = rest;
                Vector3 to = Quaternion.Euler(0, angle, 0) * rest;
                float fromYaw = 0, toYaw = angle;
                // One exchange of support in the short clips, two in a half turn.
                float t = lead ? Mathf.InverseLerp(.165f, .423f, phase)
                               : Mathf.InverseLerp(.495f, .720f, phase);
                if (half)
                {
                    float side = Mathf.Sign(angle);
                    float fraction = (lead ? 65.5f : 111f) / 180f;
                    if (phase <= times.y) midTurnAngle = angle;
                    var mid = lead ? new Vector3(-side * .023f, 0, -.135f)
                                   : new Vector3(-side * .009f, 0, .119f);
                    mid = Quaternion.Euler(0, (midTurnAngle - side * 180) * fraction, 0) * (mid * scale);
                    if (phase < times.z)
                    {
                        to = mid;
                        toYaw = midTurnAngle * fraction;
                        t = Mathf.InverseLerp(times.x, times.y, phase);
                    }
                    else
                    {
                        from = mid;
                        fromYaw = midTurnAngle * fraction;
                        t = Mathf.InverseLerp(times.z, times.w, phase);
                    }
                }

                float u = Mathf.SmoothStep(0, 1, t);
                float swing = 4 * u * (1 - u);
                Vector3 anchor = ground + facing * Vector3.Lerp(from, to, u);
                // Keep the authored swing. Fade in the world contact only at
                // the ends, where a non-nominal turn would move the sole.
                float hold = adapt * (1 - swing);
                Target = Foot.position + Vector3.ProjectOnPlane(anchor - Foot.position, Vector3.up) * hold;
                var planted = facing * Quaternion.Euler(0, Mathf.Lerp(fromYaw, toYaw, u), 0) * flat;
                targetRotation = Quaternion.Slerp(Foot.rotation, planted, hold);
                targetToe = Quaternion.Slerp(toeRotation, toeRest, hold);
                Foot.rotation = targetRotation;
                if (toes) toes.localRotation = targetToe;
                float lift = ground.y - Bottom;
                if (lift > .0006f || (swing == 0 && lift < -.001f))
                    Target.y += Mathf.Clamp(lift, -.008f, .012f);
            }

            public void SolveContact(Vector3 forward)
            {
                if ((Target - Foot.position).sqrMagnitude > .00000036f) Solve(forward);
            }

            public float Bottom
            {
                get
                {
                    float back = Foot.TransformPoint(heel).y;
                    float front = (toes ? toes : Foot).TransformPoint(tip).y;
                    // The curved front edge projects below the sample on a steep toe-off.
                    float roll = Mathf.SmoothStep(0, 1, (back - front - .115f) / .085f);
                    return Mathf.Min(back, Mathf.Min(Foot.TransformPoint(ball).y, front) - .004f * roll);
                }
            }

            float Reach(Transform root) => Vector3.Dot(Foot.position - root.position, root.forward) - rest.z;

            public void Plant(Transform root, float stride, bool first)
            {
                plant = Foot.TransformPoint(ball) + root.forward * (first ? 0 : Reach(root) * (stride - 1));
            }

            public void ResetReach() => previousReach = releaseReach = 0;
            public void Release() => releaseReach = previousReach;

            public void Follow(Transform root, float stride, float hold, float release)
            {
                float desired = Mathf.Lerp(Reach(root) * (stride - 1),
                    Vector3.Dot(plant - Foot.TransformPoint(ball), root.forward), hold);
                float correction = Mathf.Lerp(releaseReach, desired, release);
                previousReach = Mathf.MoveTowards(previousReach, correction, Time.deltaTime * 1.4f);
                OffsetReach(root, previousReach);
            }

            public void Finish(Transform root, Vector3 end, float u)
            {
                float distance = Vector3.Dot(Rest(end, root.rotation) - Foot.position, root.forward);
                OffsetReach(root, distance * Mathf.SmoothStep(0, 1, u));
            }

            void OffsetReach(Transform root, float correction)
            {
                if (Mathf.Abs(correction) < .0001f) return;
                var axis = Foot.position - thigh.position;
                float z = Vector3.Dot(axis, root.forward);
                // Shortening a step by rotating the entire leg lowers the shoe.
                // Keep the sampled ankle height and absorb the difference at the knee.
                if (Mathf.Abs(z + correction) < Mathf.Abs(z))
                {
                    Target = Foot.position + root.forward * correction;
                    targetRotation = Foot.rotation;
                    targetToe = toeRotation;
                    Solve(root.forward);
                    return;
                }
                // For longer reaches preserve the authored bend and ankle roll.
                float radius = Mathf.Sqrt(z * z + axis.y * axis.y);
                float angle = Mathf.Asin(Mathf.Clamp((z + correction) / radius, -.95f, .95f)) -
                              Mathf.Asin(Mathf.Clamp(z / radius, -.95f, .95f));
                var orientation = Foot.rotation;
                thigh.rotation = Quaternion.AngleAxis(-angle * Mathf.Rad2Deg, root.right) * thigh.rotation;
                Foot.rotation = orientation;
            }

            public void ClearToe(Transform root, float height, float weight)
            {
                // A rolling toe can brush the floor during the passing phase.
                // Keep the authored heel strike and limit the ankle correction.
                if (weight <= 0 || Foot.TransformPoint(heel).y <= Bottom + .001f) return;
                float lift = Mathf.Clamp(height - Bottom, 0, .022f * weight);
                Foot.rotation = Quaternion.AngleAxis(-lift * Mathf.Rad2Deg / .24f, root.right) * Foot.rotation;
            }

            public void Remember()
            {
                startHeight = Bottom;
                start = Foot.position;
                startRotation = Foot.rotation;
                startToe = toeRotation;
            }

            public void GroundStart(float ground)
            {
                start.y += ground - startHeight;
            }

            public void ResumeStep()
            {
                start = Target;
                startRotation = targetRotation;
                startToe = targetToe;
            }

            public void Roll(Transform root)
            {
                // During an unplanned halt the body may still be travelling.
                // Let the back heel lift instead of pulling the pelvis down.
                float behind = Vector3.Dot(root.position - start, root.forward);
                float angle = Mathf.SmoothStep(0, 26, (behind - .23f) / .30f);
                // The forefoot contact on the skinned canvas shoe is slightly
                // ahead of the toe joint as the heel comes up.
                Vector3 lever = root.forward * .179f - Vector3.up * .05f;
                float existing = Quaternion.Angle(startRotation, root.rotation * flat);
                var roll = Quaternion.AngleAxis(Mathf.Max(0, angle - existing), root.right);
                Target = start + lever - roll * lever;
                targetRotation = roll * startRotation;
                targetToe = Quaternion.Inverse(targetRotation) * startRotation * startToe;
            }

            public float StepTime(Vector3 end, Quaternion facing, float min, float max)
            {
                return Mathf.Min(max, min + Vector3.Distance(start, Rest(end, facing)) * .36f);
            }

            public void Step(Vector3 end, float progress, Quaternion facing, float floor, bool fromRoll = false)
            {
                float u = Mathf.Clamp01(progress);
                float move = Mathf.SmoothStep(0, 1, u);
                Target = Vector3.Lerp(start, end, move);
                targetRotation = Quaternion.Slerp(startRotation, facing * flat, move);
                targetToe = Quaternion.Slerp(startToe, toeRest, move);
                // Measure the sole at the actual ankle angle. A foot already
                // in swing should descend, not gain another 5 cm of height.
                Foot.rotation = targetRotation;
                if (toes) toes.localRotation = targetToe;
                float distance = Vector3.ProjectOnPlane(end - start, Vector3.up).magnitude;
                float lift = .016f * Mathf.SmoothStep(0, 1, (distance - .015f) / .28f);
                float airborne = fromRoll ? 0 : Mathf.Max(0, startHeight - floor);
                float arc = Mathf.Sin(Mathf.PI * u);
                float height = airborne * (1 - move) + Mathf.Max(0, lift - airborne) * arc * arc;
                float ankle = floor + (Foot.position.y - Bottom);
                // Carry the rolled ankle into the closing swing. The sparse
                // sole samples alone miss the flexing tread around the toe.
                Target.y = (fromRoll ? Mathf.Max(Target.y, ankle) : ankle) + height;
            }

            public float Drop()
            {
                var delta = thigh.position - Target;
                float reach = upper + lower - .003f;
                return Mathf.Max(0, delta.y - Mathf.Sqrt(Mathf.Max(0, reach * reach - delta.x * delta.x - delta.z * delta.z)));
            }

            public void Solve(Vector3 forward)
            {
                // Analytic two-bone IK, preserving the sampled knee plane and bone lengths.
                Vector3 axis = Target - thigh.position;
                float d = Mathf.Max(.001f, axis.magnitude);
                axis /= d;
                Vector3 bend = Vector3.ProjectOnPlane(shin.position - thigh.position, Foot.position - thigh.position);
                if (Vector3.Dot(bend, forward) < .01f) bend = forward;
                bend = Vector3.ProjectOnPlane(bend, axis).normalized;
                float along = (upper * upper - lower * lower + d * d) / (2 * d);
                Vector3 knee = axis * along + bend * Mathf.Sqrt(Mathf.Max(0, upper * upper - along * along));
                thigh.rotation = Quaternion.FromToRotation(shin.position - thigh.position, knee) * thigh.rotation;
                shin.rotation = Quaternion.FromToRotation(Foot.position - shin.position, Target - shin.position) * shin.rotation;
                Foot.rotation = targetRotation;
                if (toes) toes.localRotation = targetToe;
            }
        }
    }
}
