using UnityEngine;

namespace Bnu54Memorial.VoiceChat
{
    // Restore the authored jaw rest pose after humanoid evaluation during masked idle animation.
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-1000)]
    public sealed class LhzIdleJawNeutralPose : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private Transform jaw;

        [Tooltip("Closed-mouth local rotation authored on this scene's jaw bone.")]
        [SerializeField] private Quaternion neutralLocalRotation = Quaternion.identity;

        private void LateUpdate()
        {
            if (jaw == null || animator == null || !animator.isActiveAndEnabled
                || animator.runtimeAnimatorController == null)
            {
                return;
            }

            jaw.localRotation = neutralLocalRotation;
        }
    }
}
