using System.Collections.Generic;
using UnityEngine;

namespace Bnu.GuideAI
{
    // Fill a PCM clip incrementally for streamed playback and sample-aligned performance.
    public sealed class GuideReplyPlayer : MonoBehaviour
    {
        public AudioSource voiceSource;
        readonly Queue<GuideReply> queue = new Queue<GuideReply>();
        GuideMicrophoneInput input;
        GuideReply current;
        AudioClip clip;
        public int PlayedSamples { get; private set; }
        internal int CaptionSamples(GuideReply reply) => current == reply ? PlayedSamples : reply.StartSample;
        public int Completed { get; private set; }
        int uploadedSamples;
        bool started, buffering;
        double lastDataAt;
        public int BufferingCount { get; private set; }
        internal bool HasStartedReply => started && current != null;
        internal bool IsBuffering => HasStartedReply && buffering;
        internal bool ReplyFinished => playbackFinished;

        // Use the playing clip, even when the next reply has already been approved.
        internal GuideReply AudibleReply =>
            isActiveAndEnabled && HasStartedReply && !buffering && !playbackFinished &&
            voiceSource && voiceSource.clip == clip && voiceSource.isPlaying &&
            !current.Cancelled && !current.Failed ? current : null;

        internal GuideReply.CaptionCue SpokenCue
        {
            get
            {
                if (AudibleReply == null) return null;
                int sample = current.StartSample + voiceSource.timeSamples;
                if (sample >= current.SampleCount) return null;
                GuideReply.CaptionCue match = null;
                foreach (var cue in current.Captions)
                {
                    if (sample < cue.StartSample || (cue.EndSample > 0 && sample >= cue.EndSample)) continue;
                    if (match != null) return null; // Ambiguous or overlapping timestamps.
                    match = cue;
                }
                return current.PerformanceAt(match, sample);
            }
        }

        const int Rate = GuideReply.SampleRate;
        const float Fade = .22f;
        const string IdleGesture = "GuideNarration_Idle";
        const string Nod = "GuideConfirm_Nod", Palm = "GuideAnswer_PalmUp";
        const string Open = "GuideExplain_OpenHands", Both = "GuideOpenNarration";
        Animator guideAnimator;
        GuideLocomotion motion;
        GuideFaceCueController faceController;
        string activeGesture, lastGesture, penultimateGesture, mode;
        int activeGestureHash, gestureStartFrame;
        int line = -1, previousStart, readyAt;
        bool playbackFinished, invitePalmPending;
        float settledAt;

        bool DepartureBusy => input.AwaitingDeparture(current) &&
            (activeGesture != null || invitePalmPending || Time.time < settledAt);

        void LateUpdate()
        {
            if (!motion && voiceSource)
            {
                motion = voiceSource.GetComponentInParent<GuideLocomotion>();
                if (!motion) return;
                guideAnimator = motion.GetComponent<Animator>();
                faceController = motion.GetComponent<GuideFaceCueController>();
            }
            if (!guideAnimator || !guideAnimator.isActiveAndEnabled || guideAnimator.layerCount < 2 ||
                guideAnimator.GetLayerName(1) != "Speaking")
            {
                ResetGestures();
                return;
            }
            bool standing = motion.State == GuideLocomotion.MotionState.Idle ||
                motion.State == GuideLocomotion.MotionState.Arrived;
            guideAnimator.SetLayerWeight(1, Mathf.MoveTowards(guideAnimator.GetLayerWeight(1),
                standing ? 1 : 0, Time.deltaTime * 5));
            if (current == null || !started || AudioListener.pause) return;
            if (!standing || !input.IsCurrent(current))
            {
                invitePalmPending = false;
                Settle();
                return;
            }

            // Closing the route invitation is allowed beyond the last audio sample.
            // A buffering pause must never advance to the second gesture.
            if (invitePalmPending && !input.AwaitingDeparture(current)) invitePalmPending = false;
            if (activeGesture != null && GestureHasFinished())
            {
                if (!invitePalmPending || buffering) Settle();
                else StartInvitationPalm();
            }
            if (invitePalmPending && activeGesture == null && !buffering) StartInvitationPalm();
            if (AudibleReply == null || PlayedSamples >= current.SampleCount) return;

            var cue = SpokenCue;
            if (cue == null && current.Captions.Count != 0) return;
            int id = cue == null ? 0 : cue.Line >= 0 ? cue.Line : cue.Index;
            var face = cue?.ModelFace ?? GuideFaceCueExpressionPolicy.Select(GuideBubbleState.Replying,
                cue?.Text ?? current.Transcript);
            bool boundary = id != line;
            if (boundary)
            {
                line = id;
                mode = ResolveAnimation(cue);
                // Caption boundaries never cancel an ongoing stroke or queue a late replay.
                int onset = cue?.StartSample ?? 0;
                if (current.StartSample <= onset && PlayedSamples - onset <= Rate * .75f &&
                    activeGesture == null && Time.time >= settledAt)
                {
                    if (mode == "invite_follow") invitePalmPending = StartGesture(Nod);
                    else if (mode != "auto" && mode != "none")
                    {
                        string state = SingleState(mode);
                        float left = Remaining(cue, true);
                        if (face == GuideExpression.Solemn && (state == Open || state == Both)) state = Palm;
                        if ((state == Both || state == Open) && left < Duration(state)) state = Palm;
                        if ((state != lastGesture || PlayedSamples - previousStart >= 8 * Rate) && PlayedSamples >= readyAt &&
                            (face != GuideExpression.Solemn || lastGesture == null || PlayedSamples - previousStart >= 10 * Rate) &&
                            (mode == "exhibit" || left >= Duration(state))) StartGesture(state);
                    }
                }
            }
            // A specific cue owns just the onset. Its long tail can also carry accents.
            if (mode != "none" && mode != "invite_follow" && mode != "exhibit" &&
                activeGesture == null && PlayedSamples >= readyAt && Time.time >= settledAt)
                ScheduleAccent(cue, face, boundary);
        }

        string ResolveAnimation(GuideReply.CaptionCue cue)
        {
            if (current.ExhibitStage.HasValue) return "exhibit";
            string tag = cue?.ModelAnimation;
            if (tag == "invite_follow") return input.AwaitingDeparture(current) ? tag : "none";
            if (tag == null && input.AwaitingDeparture(current)) return "invite_follow";
            return tag == null || tag == "explain" ? "auto" : tag;
        }

        string SingleState(string tag)
        {
            switch (tag)
            {
                case "nod": return Nod;
                case "right_palm_up": return Palm;
                case "open_palms": return Open;
                case "right_then_both": return Both;
                case "exhibit":
                case "present_left":
                case "present_right":
                    Transform target = input.ExhibitTarget(current);
                    if (!target) return Palm;
                    var guide = motion.transform;
                    var direction = Vector3.ProjectOnPlane(target.position - guide.position, Vector3.up).normalized;
                    float side = Vector3.Dot(guide.right, direction);
                    return Mathf.Abs(side) < .35f ? Palm : side < 0 ? "GuideExhibit_Left" : "GuideExhibit_Right";
                default: return null;
            }
        }

        // Speaking layer clip lengths at speed 1, including a small end margin.
        static float Duration(string state) => state switch {
            Nod => 1.28f, Palm => 2.4f, Open => 2.68f, Both => 3.38f, _ => 2.95f
        };

        // Respect joined and split TTS captions. Reserve the next explicit onset,
        // including its cooldown, and never budget through a protected sentence.
        float Remaining(GuideReply.CaptionCue cue, bool opening)
        {
            int end = current.SampleCount;
            if (opening && !current.SynthesisComplete && cue != null && cue.EndSample == 0)
                end = Mathf.Max(end, cue.StartSample + (int)(Rate * cue.Text.Length / 4.95f));
            if (cue != null)
            {
                foreach (var next in current.Captions)
                {
                    if (next.EndSample > 0 && next.EndSample <= PlayedSamples) continue;
                    if (next.Parts == null || next.EndSample == 0) Limit(next);
                    else foreach (var part in next.Parts) Limit(part);
                }
            }
            return (end - PlayedSamples) / (float)Rate;

            void Limit(GuideReply.CaptionCue next)
            {
                if (next.StartSample <= PlayedSamples || (cue.Line >= 0 && next.Line == cue.Line)) return;
                string tag = ResolveAnimation(next);
                if (tag != "auto")
                    end = Mathf.Min(end, next.StartSample - (tag == "none" || opening ? 0 : (int)(Rate * 1.65f)));
                else if (next.ModelFace == GuideExpression.Solemn && cue.ModelFace != GuideExpression.Solemn)
                    end = Mathf.Min(end, next.StartSample);
            }
        }

        void ScheduleAccent(GuideReply.CaptionCue cue, GuideExpression face, bool boundary)
        {
            bool solemn = face == GuideExpression.Solemn, reason = face == GuideExpression.Reason;
            bool first = lastGesture == null;
            float elapsed = (PlayedSamples - (first ? current.StartSample : previousStart)) / (float)Rate;
            float earliest = solemn ? 10f : first ? .75f : reason ? 4f : 5f;
            if (elapsed < earliest) return;
            bool falling = false, pause = false;
            var brows = faceController ? faceController.VoiceBrows : null;
            bool beat = brows != null && brows.Beat(current, PlayedSamples, out falling, out pause);
            if (pause) return;
            float left = Remaining(cue, false);
            // Leave a brief neutral tail at a known stop instead of chasing the last syllable.
            if (left < Duration(Palm) + .4f) return;
            float window = solemn ? 4.5f : first ? 1.1f : 2.75f;
            if (!beat && !boundary && elapsed < earliest + window) return;
            string choice = solemn || (beat && falling) || left < Duration(Open) ? Palm :
                left >= Duration(Both) && (reason || boundary) ? Both : Open;
            if (choice == lastGesture)
            {
                if (solemn) choice = Nod;
                else if (choice != Palm) choice = Palm;
                else if (left >= Duration(Open)) choice = Open;
                else return;
            }
            // Avoid an A-B-A-B loop. Use a longer expansion only with space
            // to finish it, or acknowledge a downward accent with a small nod.
            if (!solemn && choice == penultimateGesture && lastGesture != Both)
            {
                if (beat && falling && lastGesture != Nod) choice = Nod;
                else if (left >= Duration(Both) + .8f) choice = Both;
            }
            StartGesture(choice);
        }

        void StartInvitationPalm()
        {
            invitePalmPending = false;
            if (!StartGesture(Palm)) Settle();
        }

        bool StartGesture(string name)
        {
            if (name == null) return false;
            int hash = Animator.StringToHash("Speaking." + name);
            if (!guideAnimator.HasState(1, hash)) return false;
            penultimateGesture = lastGesture;
            activeGesture = lastGesture = name;
            previousStart = PlayedSamples;
            activeGestureHash = hash;
            gestureStartFrame = Time.frameCount;
            guideAnimator.CrossFadeInFixedTime(hash, .18f, 1, 0f);
            return true;
        }

        void Settle()
        {
            if (activeGesture == null) return;
            if (guideAnimator && guideAnimator.isActiveAndEnabled && guideAnimator.layerCount > 1 &&
                guideAnimator.GetLayerName(1) == "Speaking")
                guideAnimator.CrossFadeInFixedTime(IdleGesture, Fade, 1);
            activeGesture = null;
            settledAt = Time.time + Fade;
            readyAt = PlayedSamples + (int)((Fade + 1.55f) * Rate);
        }

        void ResetGestures()
        {
            Settle();
            mode = lastGesture = penultimateGesture = null;
            invitePalmPending = false;
            line = -1;
            previousStart = readyAt = 0;
            settledAt = 0;
        }

        bool GestureHasFinished()
        {
            // The Animator can still report the previous state on the frame that requests a crossfade.
            if (Time.frameCount == gestureStartFrame) return false;
            if (guideAnimator.IsInTransition(1))
            {
                var next = guideAnimator.GetNextAnimatorStateInfo(1);
                if (next.fullPathHash == activeGestureHash) return next.normalizedTime >= 1;
            }
            var state = guideAnimator.GetCurrentAnimatorStateInfo(1);
            if (state.fullPathHash == activeGestureHash) return state.normalizedTime >= 1;
            return Time.frameCount > gestureStartFrame + 1;
        }

        void OnEnable()
        {
            input = GetComponent<GuideMicrophoneInput>();
            input.ReplyReady += Enqueue;
            input.PlaybackInterrupted += Interrupt;
        }
        void OnDisable()
        {
            input.ReplyPlayerDisabled();
            input.ReplyReady -= Enqueue;
            input.PlaybackInterrupted -= Interrupt;
            Interrupt();
        }
        void Enqueue(GuideReply reply)
        {
            if (!input.IsCurrent(reply) || reply.Pcm == null || reply.SampleCount == 0) return;
            queue.Enqueue(reply);
        }

        void Update()
        {
            if (current == null && queue.Count > 0)
            {
                current = queue.Dequeue();
                if (!input.IsCurrent(current)) { Release(); return; }
                int capacity = current.SynthesisComplete
                    ? current.SampleCount - current.StartSample : GuideReply.MaximumSamples;
                clip = AudioClip.Create("Guide reply", capacity + GuideReply.SampleRate, 1, GuideReply.SampleRate, false);
                PlayedSamples = current.StartSample;
                lastDataAt = Time.realtimeSinceStartupAsDouble;
            }
            if (current == null) return;
            if (!input.IsCurrent(current) || !voiceSource || !voiceSource.isActiveAndEnabled)
            { Interrupt(); return; }
            if (started && voiceSource.clip != clip) { Interrupt(); return; }
            if (playbackFinished)
            {
                // Keep the departure gate closed until the opening gesture has settled.
                if (!AudioListener.pause && !DepartureBusy)
                    FinishPlayback();
                return;
            }

            int available = current.SampleCount - current.StartSample;
            if (available > uploadedSamples)
            {
                int count = available - uploadedSamples;
                var samples = new float[count];
                int offset = (current.StartSample + uploadedSamples) * 2;
                for (int i = 0; i < count; i++)
                    samples[i] = (short)(current.Pcm[offset + i * 2] | current.Pcm[offset + i * 2 + 1] << 8) / 32768f;
                if (!clip.SetData(samples, uploadedSamples)) { FailPlayback("audio_upload_failed"); return; }
                uploadedSamples = available;
                lastDataAt = Time.realtimeSinceStartupAsDouble;
            }
            input.PlayingSubtitle = current.Transcript;
            if (AudioListener.pause) return;
            if (!current.SynthesisComplete && Time.realtimeSinceStartupAsDouble - lastDataAt > 15)
            { FailPlayback("audio_stream_timeout"); return; }

            int position = started ? voiceSource.timeSamples : 0;
            position = Mathf.Min(position, available);
            PlayedSamples = Mathf.Max(PlayedSamples, current.StartSample + position);
            if (started && !buffering) current.Timing?.Observe(PlayedSamples);
            // A delayed frame may observe a stopped source already in the silent
            // tail. Only a measured cursor past the last voice sample can finish
            // a reply. Elapsed time alone must never release a pending route.
            if (started && !buffering && current.SynthesisComplete && available > 0 &&
                PlayedSamples >= current.SampleCount)
            {
                PlayedSamples = current.SampleCount;
                voiceSource.Stop();
                playbackFinished = true;
                if (!DepartureBusy) FinishPlayback();
                return;
            }
            if (started && !buffering && !voiceSource.isPlaying)
            { FailPlayback("audio_stopped_externally"); return; }
            if (!started)
            {
                // Keep the larger rebuffer threshold for a real underrun.
                int startup = !current.ArrivalTicket.HasValue
                    ? Mathf.Min(120, current.StartupMilliseconds) : current.StartupMilliseconds;
                if (available < GuideReply.SampleRate * startup / 1000 && !current.SynthesisComplete) return;
                voiceSource.clip = clip;
                voiceSource.loop = false;
                voiceSource.Play();
                started = true;
                current.Timing?.Mark("play");
                input.ReportPlaybackStarted(current);
                return;
            }

            int remaining = available - position;
            if (buffering)
            {
                if (remaining >= GuideReply.SampleRate * current.ResumeMilliseconds / 1000 || current.SynthesisComplete)
                {
                    voiceSource.timeSamples = position;
                    voiceSource.UnPause();
                    buffering = false;
                }
                return;
            }
            // A single slow frame should not force an already buffered first word to
            // wait for the entire secondary buffer. Never run into unwritten samples.
            bool interactive = !current.ArrivalTicket.HasValue;
            float ahead = interactive ? Mathf.Clamp(Time.unscaledDeltaTime * 2, .035f, .055f)
                : Mathf.Max(.1f, Time.unscaledDeltaTime * 2);
            int guard = Mathf.CeilToInt(GuideReply.SampleRate * ahead * Mathf.Max(1, voiceSource.pitch));
            if (!current.SynthesisComplete && remaining <= guard)
            {
                voiceSource.Pause();
                voiceSource.timeSamples = position;
                buffering = true;
                BufferingCount++;
            }
        }

        void FailPlayback(string reason)
        {
            input.ReportPlaybackFailure(reason);
        }

        void FinishPlayback()
        {
            if (input.ConfirmPlayed(current)) Completed++;
            Release();
        }

        public void Interrupt()
        {
            while (queue.Count > 0) input.DiscardPlayback(queue.Dequeue());
            if (clip && voiceSource && voiceSource.clip == clip)
            {
                PlayedSamples = Mathf.Max(PlayedSamples,
                    Mathf.Min(current.SampleCount, current.StartSample + voiceSource.timeSamples));
                input.RecordPartial(current, PlayedSamples);
                voiceSource.Stop();
            }
            Release();
        }
        void Release()
        {
            ResetGestures();
            playbackFinished = false;
            if (input != null) input.DiscardPlayback(current);
            if (clip && voiceSource && voiceSource.clip == clip) voiceSource.clip = null;
            if (clip) Destroy(clip);
            clip = null; current = null;
            uploadedSamples = 0; started = buffering = false;
            if (input) input.PlayingSubtitle = null;
        }
    }
}
