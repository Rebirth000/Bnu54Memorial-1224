using Firecrest.Systems.FaceCue;
using UnityEngine;
using UnityEngine.UI;

namespace Bnu.GuideAI
{
    internal enum GuideBubbleState { Hidden, Waiting, Listening, Thinking, Replying, Navigating }

    [DefaultExecutionOrder(100)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Canvas), typeof(Image))]
    public sealed class GuideStatusBubble : MonoBehaviour
    {
        [SerializeField] GuideMicrophoneInput input;
        [SerializeField] Transform head;
        [SerializeField, Min(0)] float heightAboveHeadBone = .345f;
        [SerializeField] Sprite waiting;
        [SerializeField] Sprite listening;
        [SerializeField] Sprite thinking;
        [SerializeField] Sprite replying;
        [SerializeField] Sprite navigating;

        Canvas canvas;
        FaceCueCharacter character;
        Image image;
        GuideBubbleState displayed;

        void Awake()
        {
            canvas = GetComponent<Canvas>();
            image = GetComponent<Image>();
            character = head ? head.GetComponentInParent<FaceCueCharacter>() : null;
        }

        void OnEnable()
        {
            if (character) character.OnPostApply += FollowFinalHead;
        }

        void OnDisable()
        {
            if (character) character.OnPostApply -= FollowFinalHead;
            if (canvas) canvas.enabled = false;
            displayed = GuideBubbleState.Hidden;
        }

        void LateUpdate()
        {
            var state = input && input.isActiveAndEnabled && input.DialogueAllowed
                ? input.BubbleState : GuideBubbleState.Hidden;
            if (state == GuideBubbleState.Hidden || !head)
            {
                canvas.enabled = false;
                displayed = GuideBubbleState.Hidden;
                return;
            }

            if (displayed != state)
            {
                image.sprite = state switch
                {
                    GuideBubbleState.Waiting => waiting,
                    GuideBubbleState.Listening => listening,
                    GuideBubbleState.Thinking => thinking,
                    GuideBubbleState.Replying => replying,
                    GuideBubbleState.Navigating => navigating,
                    _ => null
                };
                displayed = state;
            }

            canvas.enabled = image.sprite != null;
            FollowHead();
        }

        // FaceCue can replace the presentation gesture's head pose after all
        // LateUpdates. Keep the regular update for frames without a face solve.
        void FollowFinalHead(FaceCueCharacter source)
        {
            if (head && canvas.enabled) FollowHead();
        }

        void FollowHead()
        {
            var facing = Vector3.ProjectOnPlane(head.forward, Vector3.up);
            var rotation = transform.rotation;
            // The front of a world-space Canvas faces its local -Z axis.
            if (facing.sqrMagnitude > .0001f)
                rotation = Quaternion.LookRotation(-facing, Vector3.up);
            transform.SetPositionAndRotation(head.position + Vector3.up * heightAboveHeadBone, rotation);
        }
    }
}
