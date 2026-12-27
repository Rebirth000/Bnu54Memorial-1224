using System.Collections.Generic;
using Firecrest.Systems.FaceCue;
using UnityEngine;

namespace Bnu.GuideAI
{
    // SpeechDriver owns articulation. Supply gaze and expression from the conversation.
    [DefaultExecutionOrder(50)] // Sample input and playback after their Updates, before the status bubble.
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
        const float PointingLookSpeed = 150f;
        static readonly int PresentLeft = Animator.StringToHash("Speaking.GuideExhibit_Left");
        static readonly int PresentRight = Animator.StringToHash("Speaking.GuideExhibit_Right");
        EyesDriver eyes;
        GuideLocomotion motion;
        GuideReplyPlayer player;
        GuideVoiceBrows voiceBrows;
        GuideBrowFusion browFusion;
        ProsodyDriver prosody;
        bool restoreProsodyBrow;
        EmotionDriver emotions;
        bool Layered => emotions && emotions.EmotionSourceMode == EmotionDriver.EmotionSource.Layered;
        IEmotionPlayHandle expression;
        const float ExpressionFadeSeconds = .38f;
        readonly List<(IEmotionPlayHandle handle, float strength, double start)> fading = new(2);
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
            var resolver = GetComponent<FaceCueResolver>();
            voiceBrows = new GuideVoiceBrows(resolver);
            browFusion = new GuideBrowFusion(resolver, emotions, eyes);
        }

        void OnEnable()
        {
            if (brain) brain.OnPostApply += browFusion.Capture;
            // The custom layers own the speaking brows, including vertical accents.
            restoreProsodyBrow = prosody && prosody.UseProsodyBrow;
            if (restoreProsodyBrow) prosody.UseProsodyBrow = false;
        }

        void Update()
        {
            FadePreviousExpressions();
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
            bool explainingDisplay = input.IntroducingDisplay;
            Transform view = stations ? stations.playerView : null;
            // Match the active gesture, whose side is selected from the exhibit's
            // position relative to this guide. Resume visitor tracking on exit.
            bool allowGaze = !travelling && !motion.TurningToWait;
            bool seeVisitor = allowGaze && InView(view, explainingDisplay);
            if (!allowGaze) ResetPresentation();
            var exhibit = allowGaze ? PresentationFocus(seeVisitor ? view : null, explainingDisplay) : null;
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
            bool replying = next == GuideBubbleState.Replying && player;
            var playing = replying ? player.AudibleReply : null;
            int sample = player ? player.PlayedSamples : 0;
            voiceBrows.Tick(playing, sample, currentExpression);
            bool stalled = replying && (player.IsBuffering || AudioListener.pause);
            // AudioRenderer advances by the capture interval even when rendering faster or slower.
            float interval = Time.captureDeltaTime > 0f ? Time.captureDeltaTime : Time.unscaledDeltaTime;
            browFusion.Tick(playing, sample, currentExpression, stalled, interval);
            if (next == state) return;
            ReleaseState();
            state = next;
            if (next == GuideBubbleState.Listening)
            {
                // The guide's Listening Demeanor Palette is empty. Focused owns
                // the expression while FaceCue keeps its listening gaze and blink state.
                brain.SetListeningToSpeaker(this, true);
                listening = true;
            }
            else if (next == GuideBubbleState.Thinking)
            {
                // The response delay is variable. ReleaseState ends the cognitive
                // state, while the one-shot facial expression can relax naturally.
                thought = brain.HoldThinking(lookAway: false);
            }
        }

        internal GuideVoiceBrows VoiceBrows => voiceBrows;

        void ResetPresentation()
        {
            presentingSide = 0;
            returnDuration = 0;
        }

        Transform PresentationFocus(Transform visitor, bool explainingDisplay)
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
            bool followVisitor = explainingDisplay && visitor;
            if (!presenting && presentingSide == 0 && !followVisitor) return null;

            // Some displays are behind the shoulder. Limit the look to a
            // comfortable head turn and return to the visitor as the hand drops.
            if (!exhibitFocus)
            {
                exhibitFocus = new GameObject("Guide exhibit focus").transform;
                exhibitFocus.gameObject.hideFlags = HideFlags.DontSave;
                exhibitFocus.SetParent(transform, false);
            }
            Vector3 toVisitor = visitor ? visitor.position - head.position : transform.forward * 2.5f;
            Vector3 rest = toVisitor.normalized;
            float distance = 2.5f;
            // Keep one continuous sight line through the pause between the
            // platform and video prompts, even when they point to opposite sides.
            if (presentingSide == 0 && target != exhibitFocus)
                focusDirection = followVisitor && target != visitor ? head.forward : rest;
            if (presenting)
            {
                if (presentingSide != side || returnDuration > 0)
                {
                    focusFrom = focusDirection;
                    presentingSide = side;
                    returnDuration = 0;
                }
                Vector3 toward = Quaternion.AngleAxis(side * 44f, Vector3.up) * transform.forward;
                Vector3 aim = Vector3.Slerp(focusFrom, (toward - Vector3.up * .1f).normalized,
                    Mathf.SmoothStep(0, 1, phase / .21f));
                focusDirection = followVisitor ? Vector3.RotateTowards(focusDirection, aim,
                    PointingLookSpeed * Mathf.Deg2Rad * Time.deltaTime, 0) : aim;
            }
            else if (presentingSide != 0)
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
                    if (!followVisitor) return null;
                }
            }
            else
            {
                focusDirection = Vector3.RotateTowards(focusDirection, rest,
                    ReturnSpeed * Mathf.Deg2Rad * Time.deltaTime, 0);
                distance = toVisitor.magnitude;
            }
            exhibitFocus.position = head.position + focusDirection * distance;
            return exhibitFocus;
        }

        void UpdateExpression(GuideBubbleState next)
        {
            // A paused stream has no audible caption. Preserve the existing cue
            // so resuming the same sentence doesn't replay its initial emphasis.
            if (next == GuideBubbleState.Replying && state == next && player && player.IsBuffering)
                return;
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

        // An early Release shortens the whole layered cue and can move its brow
        // fall into the past. Fade the outgoing handle on its original schedule.
        void FadePreviousExpressions(bool finish = false)
        {
            for (int i = fading.Count - 1; i >= 0; --i)
            {
                var (handle, strength, start) = fading[i];
                if (handle.IsActive)
                {
                    float t = finish ? 1f : (float)(Time.timeAsDouble - start) / ExpressionFadeSeconds;
                    handle.SetIntensity(Mathf.SmoothStep(strength, 0f, t));
                    if (t < 1f) continue;
                    handle.Release();
                }
                fading.RemoveAt(i);
            }
        }

        void SetExpression(GuideExpression preset)
        {
            if (expression?.IsActive == true)
            {
                if (Layered && emotions.isActiveAndEnabled && isActiveAndEnabled)
                    fading.Add((expression, lastStrength, Time.timeAsDouble));
                else
                    expression.Release();
            }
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

        bool InView(Transform view, bool explainingDisplay)
        {
            if (!head || !view || !view.gameObject.activeInHierarchy) return false;
            Vector3 offset = view.position - head.position;
            // Use the body as the reference so a gaze shift cannot extend its own range.
            float range = ownsTarget ? 5.5f : 5f;
            float sqr = offset.sqrMagnitude;
            if (sqr < .09f || sqr > range * range) return false;
            if (explainingDisplay)
            {
                // The feet stay aligned with the exhibit. Track a visitor at either
                // shoulder independently of headset height and the pointing pose.
                var bearing = Vector3.ProjectOnPlane(view.position - transform.position, Vector3.up);
                float limit = ownsTarget ? 115f : 105f;
                return Vector3.Angle(transform.forward, bearing) <= limit;
            }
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
            browFusion?.Reset();
            ResetPresentation();
            // Media can interrupt a reply while the face still renders.
            if (isActiveAndEnabled && brain && brain.isActiveAndEnabled)
                voiceBrows?.Tick(null, 0, GuideExpression.Neutral);
            else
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
            if (brain) brain.OnPostApply -= browFusion.Capture;
            Release();
            FadePreviousExpressions(finish: true);
            if (restoreProsodyBrow && prosody) prosody.UseProsodyBrow = true;
            restoreProsodyBrow = false;
        }

        void OnDestroy()
        {
            browFusion?.Dispose();
            if (exhibitFocus) Destroy(exhibitFocus.gameObject);
        }
    }
}
