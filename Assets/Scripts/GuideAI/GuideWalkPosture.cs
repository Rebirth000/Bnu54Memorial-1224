using UnityEngine;

namespace Bnu.GuideAI
{
    // Work after Humanoid retargeting. Changing the spine muscles of this avatar
    // also moves the reconstructed hips and planted feet. These offsets affect
    // only the upper body, and are removed before the next Animator evaluation.
    internal sealed class GuideWalkPosture
    {
        readonly Transform root, leftHip, rightHip;
        readonly Transform[] joints;
        readonly Quaternion[] original;
        Quaternion basis, inverse;
        float weight;
        bool applied;

        public GuideWalkPosture(Animator animator)
        {
            root = animator.transform;
            Transform Bone(HumanBodyBones bone) => animator.GetBoneTransform(bone);
            leftHip = Bone(HumanBodyBones.LeftUpperLeg);
            rightHip = Bone(HumanBodyBones.RightUpperLeg);
            joints = new[]
            {
                Bone(HumanBodyBones.Spine), Bone(HumanBodyBones.Chest), Bone(HumanBodyBones.Neck),
                Bone(HumanBodyBones.LeftUpperArm), Bone(HumanBodyBones.LeftLowerArm), Bone(HumanBodyBones.LeftHand),
                Bone(HumanBodyBones.RightUpperArm), Bone(HumanBodyBones.RightLowerArm), Bone(HumanBodyBones.RightHand)
            };
            original = new Quaternion[joints.Length];
        }

        public void Restore()
        {
            if (!applied) return;
            for (int i = 0; i < joints.Length; i++)
                if (joints[i]) joints[i].localRotation = original[i];
            applied = false;
        }

        public void Apply(GuideWalkCycle gait, bool walking, float blendSeconds)
        {
            // Ease into the first right contact and settle before the feet close.
            // Normal and abbreviated entries share the same weight at contact.
            if (!walking)
                weight = Mathf.MoveTowards(weight, 0, Time.deltaTime / Mathf.Max(.01f, blendSeconds));
            else if (gait.Current == GuideWalkCycle.Part.Start)
                weight = Mathf.SmoothStep(0, 1, gait.Frame / GuideWalkCycle.First);
            else if (gait.Stopping)
                weight = Mathf.SmoothStep(1, 0, (gait.Frame - GuideWalkCycle.Step) /
                    (GuideWalkCycle.Close - GuideWalkCycle.Step));
            else weight = 1;
            if (weight <= 0) return;

            // Read the actual animated pelvis, including blends, short steps and
            // changing playback speed. The hip line yaws about 4.6 degrees and
            // tilts about 2.2 degrees in the authored cycle. Remove their shared
            // component to get the weight transfer between the two contacts.
            basis = root.rotation;
            inverse = Quaternion.Inverse(basis);
            Vector3 span = inverse * (rightHip.position - leftHip.position).normalized;
            float swing = Mathf.Clamp(-span.z / .08f, -1.1f, 1.1f);
            float transfer = Mathf.Clamp(-span.y / .037f - .35f * swing, -1.1f, 1.1f);
            float pitch = (5.6f + .30f * (swing * swing - transfer * transfer) + .35f * transfer * swing) * weight;
            float yaw = -(2.10f * swing + .75f * transfer) * weight;
            float roll = (1.08f * transfer + .32f * swing) * weight;
            Rotate(0, pitch * .72f, yaw * .4f, roll * .16f);
            Rotate(1, pitch * .28f, yaw * .6f, roll * .84f);
            Rotate(2, -pitch * .94f, -yaw * .87f, -roll * .90f); // Keep the gaze steady.
            Arm(3, -1, -swing, -transfer, pitch, yaw, roll);
            Arm(6, 1, swing, transfer, pitch, yaw, roll);
            applied = true;
        }

        void Arm(int i, float side, float lead, float follow, float pitch, float yaw, float roll)
        {
            // The upper arm leads. Flex the elbow a little later and let the
            // wrist finish the arc instead of turning all three joints together.
            float reach = (3.36f * lead - .36f * follow) * weight;
            float arc = side * (.42f - .48f * lead + .50f * follow - .48f * lead * lead) * weight;
            Rotate(i, -pitch * .46f - reach, -yaw * .5f, arc - roll * .67f);
            Rotate(i + 1, -(2.30f * lead + 2.25f * follow + .36f) * weight, 0, 0);
            Rotate(i + 2, (1.56f * lead - 2.7f * follow) * weight,
                side * (1.25f * lead + 2.5f * follow) * weight, -side * (.72f + .81f * follow) * weight);
        }

        void Rotate(int index, float pitch, float yaw, float roll)
        {
            var joint = joints[index];
            if (!joint) return;
            original[index] = joint.localRotation;
            joint.rotation = basis * Quaternion.Euler(pitch, yaw, roll) * inverse * joint.rotation;
        }
    }
}
