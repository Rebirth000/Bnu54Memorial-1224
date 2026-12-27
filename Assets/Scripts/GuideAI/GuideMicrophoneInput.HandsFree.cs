using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Bnu.GuideAI
{
    public sealed partial class GuideMicrophoneInput
    {
        GuideSpeechDetector detector;
        // In-memory only. The longer history covers soft onsets during overlapping speech.
        readonly float[] recent = new float[30 * FrameSize];
        int writeFrame, bufferedFrames, attacks, silence, spokenFrames;
        int utteranceSamples;
        bool clearSpeech, waitForSilence;
        const double JoinSeconds = 1.2;
        const double FrameSeconds = (double)FrameSize / Rate;
        const int StartFrames = 4;
        // A weak onset can take a few 20 ms frames to become detectable.
        const double OnsetTolerance = (StartFrames - 1) * FrameSeconds;
        double mergeUntil, attackStart;
        Queue<(GuideQwenAsr Asr, double Deadline)> earlierTurns = new();
        string previousWords = "";
        GuidePreparedSpeech warmVoice;
        CancellationTokenSource warmOwner;

        void StartRecognition()
        {
            string station = null;
            if (navigation.Protocol.HasReachedDestination)
                station = GetComponent<GuideStationRegistry>()?.Get(navigation.Protocol.Destination).VisitorName;
            asrTurn = new GuideQwenAsr(configuration.ResolveAsrEndpoint(), configuration.ReadAsrApiKey(), Rate, station);
        }

        void ResetDetector()
        {
            detector?.Reset();
            referenceReply = null;
            Array.Clear(recent, 0, recent.Length);
            writeFrame = bufferedFrames = attacks = silence = 0;
            waitForSilence = false;
        }

        void ReleaseWarmup()
        {
            dialogue?.WebSearch.CancelLookup();
            if (warmOwner == null) return;
            warmOwner.Cancel();
            _ = warmVoice.StopAsync();
            warmOwner.Dispose();
            warmOwner = null;
            warmVoice = null;
        }

        void ResetUtterance()
        {
            Recording = clearSpeech = false;
            attacks = spokenFrames = 0;
            mergeUntil = 0;
            while (earlierTurns.Count > 0) earlierTurns.Dequeue().Asr.Dispose();
            previousWords = "";
            ReleaseWarmup();
        }

        bool CollectEarlierWords()
        {
            // Each detached ASR stream retains its own deadline. Never execute the
            // end of a command if the recognizer lost its preceding qualifier.
            while (earlierTurns.Count > 0)
            {
                var (asr, deadline) = earlierTurns.Peek();
                var end = asr.Completion;
                if (!end.IsCompleted && GuideDialogue.Clock < deadline) break;
                if (end.Status != TaskStatus.RanToCompletion || string.IsNullOrWhiteSpace(end.Result))
                {
                    ResetSession();
                    waitForSilence = true;
                    Status = end.IsCompleted ? "连续语音识别失败，请重试" : "千问识别超时，请重试";
                    return false;
                }
                previousWords += end.Result;
                earlierTurns.Dequeue().Asr.Dispose();
            }
            return true;
        }

        // Decide by the start of an attack, not by the fourth frame that proves it.
        // Bound the grace period even if the device stops sending packets.
        bool ContinuationPossible(double now) => now <= mergeUntil ||
            (attacks > 0 && attackStart <= mergeUntil && now - attackStart <= (StartFrames + 2) * FrameSeconds);

        void MonitorFrame(float[] frame)
        {
            if (!DialogueAllowed || !isActiveAndEnabled) return;
            detector ??= new GuideSpeechDetector();
            bool playing = replyPlayer && replyPlayer.AudibleReply != null;
            bool voicedFrame = detector.Detect(frame, playing);
            silence = voicedFrame ? 0 : Math.Min(1000, silence + 1);
            if (waitForSilence)
            {
                if (silence >= 12) { waitForSilence = false; attacks = bufferedFrames = 0; }
                return;
            }

            if (!Recording)
            {
                Array.Copy(frame, 0, recent, writeFrame * FrameSize, FrameSize);
                writeFrame = (writeFrame + 1) % 30;
                bufferedFrames = Math.Min(30, bufferedFrames + 1);
                if (voicedFrame && attacks == 0) attackStart = GuideDialogue.Clock;
                attacks = voicedFrame ? attacks + 1 : 0;
                if (attacks >= (playing ? 5 : StartFrames)) BeginUtterance(playing);
                return;
            }

            // The decoder takes ownership. Never enqueue the monitor's reusable buffer.
            asrTurn.Push((float[])frame.Clone());
            utteranceSamples += frame.Length;
            if (voicedFrame) spokenFrames++;
            if (utteranceSamples >= Rate * LimitSeconds)
            {
                EndUtterance();
                waitForSilence = true;
            }
            else if (silence >= 5 && ShouldClose(silence, previousWords + asrTurn.Partial)) EndUtterance();
        }

        // Endpointing only uses silence, transcript length and punctuation.
        // Short partials can lag the audio, so allow more time for a continuation.
        static bool ShouldClose(int gaps, string partial)
        {
            if (gaps >= 40) return true;
            if (string.IsNullOrWhiteSpace(partial)) return gaps >= 32;
            char last = partial[partial.Length - 1];
            if (last is '，' or ',' or '、' or '…') return gaps >= 31;
            if (last is '。' or '？' or '?' or '！' or '!') return gaps >= 5;
            if (partial.Length <= 5) return gaps >= 33;
            return gaps >= 10;
        }

        void BeginUtterance(bool playing)
        {
            // Preserve the preceding fragment if the visitor continues speaking before
            // the response. No old answer or action is allowed to escape cancellation.
            int onsetFrames = attacks;
            bool joining = !playing && ApprovedReply == null && mergeUntil > 0 &&
                ContinuationPossible(GuideDialogue.Clock);
            string prefix = "";
            Queue<(GuideQwenAsr Asr, double Deadline)> earlier = null;
            if (joining)
            {
                if (finishing)
                {
                    if (!CollectEarlierWords()) return;
                    prefix = previousWords;
                    earlier = earlierTurns;
                    earlierTurns = new();
                    earlier.Enqueue((asrTurn, asrReleasedAt + 3));
                    asrTurn = null;
                }
                else prefix = previousWords;
            }
            StopForInteraction();
            previousWords = prefix;
            if (earlier != null) earlierTurns = earlier;
            mergeUntil = 0;
            spokenFrames = onsetFrames;
            attacks = 0;
            clearSpeech = false;
            AsrFinalText = "";
            PublishPartial("");
            try
            {
                StartRecognition();
                Recording = true;
                Status = "正在听 · 千问识别";
                CaptureStarted?.Invoke();
                // No chat, speech or actions are generated from provisional words.
                warmOwner = new CancellationTokenSource();
                warmVoice = new GuidePreparedSpeech(configuration, warmOwner.Token);
                warmVoice.Prepare();
                int frames = Math.Min(bufferedFrames, playing ? 30 : 16);
                var onset = new float[frames * FrameSize];
                for (int n = 0; n < frames; n++)
                    Array.Copy(recent, ((writeFrame + 30 - frames + n) % 30) * FrameSize,
                        onset, n * FrameSize, FrameSize);
                bufferedFrames = 0;
                utteranceSamples = onset.Length;
                asrTurn.Push(onset);
            }
            catch (Exception error)
            {
                ResetSession();
                waitForSilence = true;
                Status = "无法开始识别 · " + error.GetType().Name;
            }
        }

        void EndUtterance()
        {
            asrReleasedAt = GuideDialogue.Clock;
            Recording = false;
            finishing = true;
            // A brief isolated sound with no text should not elicit a spoken retry.
            clearSpeech = spokenFrames >= 14;
            // Silence already consumed for ASR endpointing counts toward the same window.
            mergeUntil = asrReleasedAt + Math.Max(0, JoinSeconds + OnsetTolerance - silence * FrameSeconds);
            Status = "正在确认识别结果";
            asrTurn.Finish();
        }

        // Only the two prescribed notices are cacheable. Never store visitor audio,
        // ordinary answers, or dynamically worded clarification questions.
        readonly Dictionary<string, byte[]> notices = new();
        string NoticeKey(string id) => configuration.SpeechModel + "/" + configuration.SpeechVoice + "/" + id;

        void RememberPrompt(string id, GuideReply reply)
        {
            if (reply.Transcript == GuideControlVoice.Text(id) && reply.SampleCount > 0)
                notices[NoticeKey(id)] = reply.Pcm;
        }

        bool TryPrompt(string id, string text, out byte[] bytes)
        {
            if (id is "RepeatRequest" or "OffTopic" && text == GuideControlVoice.Text(id) &&
                notices.TryGetValue(NoticeKey(id), out bytes)) return true;
            return GuideControlVoice.TryLoad(configuration, id, text, out bytes);
        }
    }
}
