using Firecrest.Systems.FaceCue;
using UnityEngine;

namespace Bnu.GuideAI
{
    // SpeechDriver owns articulation. Supply gaze and expression from the conversation.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(FaceCueBrain), typeof(GuideLocomotion))]
    public sealed class GuideFaceCueController : MonoBehaviour
    {
        [SerializeField] GuideMicrophoneInput input;
        [SerializeField] GuideStationRegistry stations;
        [SerializeField] Transform head;

        FaceCueBrain brain;
        Animator animator;
        Transform exhibitFocus;
        int presentingSide;
        Vector3 focusDirection, focusFrom;
        float returnElapsed, returnDuration;
        const float ReturnSpeed = 85f;
        static readonly int PresentLeft = Animator.StringToHash("Speaking.GuideExhibit_Left");
        static readonly int PresentRight = Animator.StringToHash("Speaking.GuideExhibit_Right");
        EyesDriver eyes;
        GuideLocomotion motion;
        GuideReplyPlayer player;
        GuideVoiceBrows voiceBrows;
        ProsodyDriver prosody;
        bool restoreProsodyBrow;
        EmotionDriver emotions;
        bool Layered => emotions && emotions.EmotionSourceMode == EmotionDriver.EmotionSource.Layered;
        IEmotionPlayHandle expression;
        int expressionStartSample;
        float lastStrength;
        GuideReply.CaptionCue activeCue;
        string activeText;
        GuideExpression currentExpression;
        Transform target;
        GuideBubbleState state;
        IDriveHandle thought;
        bool listening;
        bool ownsTarget;
        bool restoreVisibilityFreeze;

        void Awake()
        {
            brain = GetComponent<FaceCueBrain>();
            animator = GetComponent<Animator>();
            eyes = GetComponent<EyesDriver>();
            motion = GetComponent<GuideLocomotion>();
            prosody = GetComponent<ProsodyDriver>();
            emotions = GetComponent<EmotionDriver>();
            player = input ? input.GetComponent<GuideReplyPlayer>() : null;
            voiceBrows = new GuideVoiceBrows(GetComponent<FaceCueResolver>());
        }

        void OnEnable()
        {
            // The voice contour layer replaces the built-in energy-only accent channel.
            restoreProsodyBrow = prosody && prosody.UseProsodyBrow;
            if (restoreProsodyBrow) prosody.UseProsodyBrow = false;
        }

        void Update()
        {
            if (!brain || !brain.isActiveAndEnabled || !input || !input.isActiveAndEnabled ||
                !input.DialogueAllowed || !motion || !motion.isActiveAndEnabled)
            {
                Release();
                return;
            }

            var next = input.BubbleState;
            // A visitor behind the guide crosses the tracking cone mid-turn.
            // Let the turn lead with its own head motion until the body settles.
            bool travelling = next == GuideBubbleState.Navigating ||
                motion.State == GuideLocomotion.MotionState.Walking ||
                (motion.State == GuideLocomotion.MotionState.Turning && !motion.FacingVisitor);
            Transform view = stations ? stations.playerView : null;
            // Match the active gesture, whose side is selected from the exhibit's
            // position relative to this guide. Resume visitor tracking on exit.
            bool allowGaze = !travelling && !motion.TurningToWait;
            bool seeVisitor = allowGaze && InView(view);
            if (!allowGaze) ResetPresentation();
            var exhibit = allowGaze ? PresentationFocus(seeVisitor ? view : null) : null;
            bool track = exhibit || seeVisitor;
            if (exhibit) view = exhibit;
            if (!track || target != view || (ownsTarget && !brain.IsLookTargetOverrideOwner(this)))
                ReleaseTarget();
            if (track && !ownsTarget && !brain.IsLookTargetOverridePresent)
            {
                brain.SetLookTarget(this, view);
                target = view;
                ownsTarget = true;
            }
            motion.VisitorGazeDriven = ownsTarget && eyes && eyes.isActiveAndEnabled;
            // A visibility freeze must not leave a stale pose while the body turns.
            KeepFaceLive(exhibit || motion.TurningToWait || (motion.FacingVisitor && motion.VisitorGazeDriven) ||
                         next == GuideBubbleState.Listening || next == GuideBubbleState.Thinking ||
                         next == GuideBubbleState.Replying);

            if (travelling) next = GuideBubbleState.Navigating;
            UpdateExpression(next);
            voiceBrows.Tick(next == GuideBubbleState.Replying && player ? player.AudibleReply : null,
                player ? player.PlayedSamples : 0, currentExpression);
            if (next == state) return;
            ReleaseState();
            state = next;
            if (next == GuideBubbleState.Listening)
            {
                brain.SetListeningToSpeaker(this, true);
                listening = true;
            }
            else if (next == GuideBubbleState.Thinking)
            {
                // Keep tracking the visitor while the brows and lips convey thought.
                thought = brain.StartThinking(.55f, lookAway: false);
            }
        }

        internal GuideVoiceBrows VoiceBrows => voiceBrows;

        void ResetPresentation()
        {
            presentingSide = 0;
            returnDuration = 0;
        }

        Transform PresentationFocus(Transform visitor)
        {
            if (!head || !animator || !animator.isActiveAndEnabled || animator.layerCount < 2)
            {
                ResetPresentation();
                return null;
            }
            var pose = animator.IsInTransition(1)
                ? animator.GetNextAnimatorStateInfo(1) : animator.GetCurrentAnimatorStateInfo(1);
            int side = pose.fullPathHash == PresentLeft ? -1 : pose.fullPathHash == PresentRight ? 1 : 0;
            float phase = Mathf.Clamp01(pose.normalizedTime);
            bool presenting = side != 0 && phase < .70f;
            if (!presenting && presentingSide == 0) return null;

            // Some displays are behind the shoulder. Limit the look to a
            // comfortable head turn and return toward centre as the hand drops.
            if (!exhibitFocus)
            {
                exhibitFocus = new GameObject("Guide exhibit focus").transform;
                exhibitFocus.gameObject.hideFlags = HideFlags.DontSave;
                exhibitFocus.SetParent(transform, false);
            }
            Vector3 toVisitor = visitor ? visitor.position - head.position : transform.forward * 2.5f;
            Vector3 rest = toVisitor.normalized;
            float distance = 2.5f;
            if (presenting)
            {
                if (presentingSide != side || returnDuration > 0)
                {
                    focusFrom = presentingSide == 0 ? rest : focusDirection;
                    presentingSide = side;
                    returnDuration = 0;
                }
                Vector3 toward = Quaternion.AngleAxis(side * 44f, Vector3.up) * transform.forward;
                focusDirection = Vector3.Slerp(focusFrom, (toward - Vector3.up * .1f).normalized,
                    Mathf.SmoothStep(0, 1, phase / .21f));
            }
            else
            {
                // Keep the same target through the gesture fade, even if the
                // voice ends early. Hand off only once both sight lines agree.
                if (returnDuration <= 0)
                {
                    focusFrom = focusDirection;
                    returnElapsed = 0;
                    // SmoothStep's peak slope is 1.5 times its average.
                    returnDuration = Mathf.Max(.68f, 1.5f * Vector3.Angle(focusFrom, rest) / ReturnSpeed);
                }
                returnElapsed += Time.deltaTime;
                float u = Mathf.SmoothStep(0, 1, returnElapsed / returnDuration);
                Vector3 aim = Vector3.Slerp(focusFrom, rest, u);
                focusDirection = Vector3.RotateTowards(focusDirection, aim,
                    ReturnSpeed * Mathf.Deg2Rad * Time.deltaTime, 0);
                distance = Mathf.Lerp(distance, toVisitor.magnitude, u);
                if (u >= 1 && Vector3.Angle(focusDirection, rest) < .35f)
                {
                    ResetPresentation();
                    return null;
                }
            }
            exhibitFocus.position = head.position + focusDirection * distance;
            return exhibitFocus;
        }

        void UpdateExpression(GuideBubbleState next)
        {
            var cue = next == GuideBubbleState.Replying && player ? player.SpokenCue : null;
            if (next == state && cue == activeCue && cue?.Text == activeText)
            {
                if (cue != null) SoftenHeldExpression();
                return;
            }
            activeCue = cue;
            activeText = cue?.Text;
            var preset = cue?.ModelFace ?? GuideFaceCueExpressionPolicy.Select(next, activeText);
            if (preset == currentExpression && (cue == null || expression?.IsActive == true)) return;
            SetExpression(preset);
        }

        // Ease away from the initial emphasis once, even when multiple captions share a tone.
        void SoftenHeldExpression()
        {
            if ((currentExpression != GuideExpression.Solemn && currentExpression != GuideExpression.Question)
                || expression?.IsActive != true) return;
            float seconds = (player.PlayedSamples - expressionStartSample) / (float)GuideReply.SampleRate;
            if (seconds <= 1.2f) return;
            var scale = Mathf.SmoothStep(1f, .68f, (seconds - 1.2f) / 2.5f);
            float strength = GuideFaceCueExpressionPolicy.Settings(currentExpression, Layered).strength * scale;
            if (Mathf.Abs(lastStrength - strength) < .001f) return;
            expression.SetIntensity(strength);
            lastStrength = strength;
        }

        void SetExpression(GuideExpression preset)
        {
            if (expression?.IsActive == true) expression.Release();
            expression = null;
            currentExpression = preset;
            if (preset == GuideExpression.Neutral || !emotions || !emotions.isActiveAndEnabled) return;
            bool layered = Layered;
            var config = GuideFaceCueExpressionPolicy.Settings(preset, layered);
            expressionStartSample = player ? player.PlayedSamples : 0;
            lastStrength = config.strength;
            if (layered)
            {
                // Let the library set the master envelope and each recipe's timing.
                expression = emotions.Play(config.name, config.strength, config.hold, leaveResidualMood: false);
                return;
            }
            // Ease out of the low, serious brow as the question opens. Keep the other
            // presets responsive, especially the brief listening and welcome cues.
            float rise = preset == GuideExpression.Question ? .86f : .32f;
            float fall = preset == GuideExpression.Solemn ? .65f :
                         preset == GuideExpression.Question ? .50f : .34f;
            expression = emotions.Play(config.name, config.strength, config.hold,
                rampUp: rise, rampDown: fall, leaveResidualMood: false);
        }

        bool InView(Transform view)
        {
            if (!head || !view || !view.gameObject.activeInHierarchy) return false;
            Vector3 offset = view.position - head.position;
            // Use the body as the reference so a gaze shift cannot extend its own range.
            float range = ownsTarget ? 5.5f : 5f;
            float sqr = offset.sqrMagnitude;
            if (sqr < .09f || sqr > range * range) return false;
            // Keep an acquired target through the turn preparation, even just past
            // the shoulder. Reacquire only in front, so crossing behind cannot flip sides.
            float minDot = motion.FacingVisitor ? (ownsTarget ? -.5f : 0f) : (ownsTarget ? .55f : .65f);
            return Vector3.Dot(transform.forward, offset) > minDot * Mathf.Sqrt(sqr);
        }

        void KeepFaceLive(bool active)
        {
            if (active && brain && brain.VisibilityFreezeEnabled)
            {
                brain.VisibilityFreezeEnabled = false;
                restoreVisibilityFreeze = true;
            }
            else if (!active && restoreVisibilityFreeze)
            {
                if (brain) brain.VisibilityFreezeEnabled = true;
                restoreVisibilityFreeze = false;
            }
        }

        void ReleaseTarget()
        {
            if (motion) motion.VisitorGazeDriven = false;
            if (ownsTarget && brain) brain.TryReleaseLookTargetOverride(this);
            ownsTarget = false;
            target = null;
        }

        void ReleaseState()
        {
            if (listening && brain) brain.TryReleaseListeningToSpeakerOverride(this);
            listening = false;
            if (thought != null && brain && thought.IsActive) thought.Release();
            thought = null;
            state = GuideBubbleState.Hidden;
        }

        void Release()
        {
            ResetPresentation();
            voiceBrows?.Reset();
            activeCue = null;
            activeText = null;
            SetExpression(GuideExpression.Neutral);
            KeepFaceLive(false);
            ReleaseState();
            ReleaseTarget();
        }

        void OnDisable()
        {
            Release();
            if (restoreProsodyBrow && prosody) prosody.UseProsodyBrow = true;
            restoreProsodyBrow = false;
        }

        void OnDestroy()
        {
            if (exhibitFocus) Destroy(exhibitFocus.gameObject);
        }
    }
}
