#if UNITY_EDITOR_WIN || (UNITY_STANDALONE_WIN && !UNITY_EDITOR)
#define GUIDE_WINDOWS_MIC
#endif
using System;
using UnityEngine;
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif

namespace Bnu.GuideAI
{
    // The monitor owns the physical device. Cancelling a question must not close it.
    public sealed partial class GuideMicrophoneInput
    {
        internal const string InputHint = "直接说话即可 · 可随时插话";
        bool hasFocus, paused, monitorFault;
        double retryAfter;
        internal bool DeviceUnavailable => monitorFault || selected == null;
        AudioClip monitorClip;
        string monitorDevice;
        int monitorPosition, resamplePhase, framePosition;
        double resampleSum, lastPacket;
        float[] channels;
        const int FrameSize = Rate / 50;
        readonly float[] micFrame = new float[FrameSize];
#if GUIDE_WINDOWS_MIC
        GuideWindowsMicrophone.Capture continuous;
#endif

        void OnApplicationPause(bool value)
        {
            paused = value;
            if (value) OnApplicationFocus(false);
            else hasFocus = Application.isFocused;
        }

        void StopMonitoring()
        {
#if GUIDE_WINDOWS_MIC
            if (continuous != null) continuous.Stopped = true;
            continuous = null;
#endif
            if (monitorClip)
            {
                try { Microphone.End(monitorDevice); }
                catch (Exception) { /* A disconnected input has already stopped. */ }
                Destroy(monitorClip);
            }
            monitorClip = null;
            monitorDevice = null;
            framePosition = resamplePhase = monitorPosition = 0;
            resampleSum = 0;
            ResetDetector();
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        bool requestedMicrophone;

        // Only reached on open/recovery. Avoid JNI polling while recording and
        // never start capturing if this installation cannot complete a turn.
        bool AndroidInputReady(bool allowPrompt)
        {
            if (string.IsNullOrEmpty(configuration.ReadTextApiKey()) ||
                string.IsNullOrEmpty(configuration.ReadSpeechApiKey()))
                Status = "请先配置头显端的导游服务凭据";
            else if (Permission.HasUserAuthorizedPermission(Permission.Microphone))
                return true;
            else
            {
                Status = "请允许麦克风权限以使用语音导览";
                if (allowPrompt && !requestedMicrophone)
                {
                    requestedMicrophone = true;
                    Permission.RequestUserPermission(Permission.Microphone);
                }
            }
            if (monitorClip) StopMonitoring();
            devices = Array.Empty<string>();
            selected = null;
            monitorFault = true;
            retryAfter = GuideDialogue.Clock + 1;
            return false;
        }
#endif

        void UpdateMonitoring()
        {
            if (!hasFocus || paused || !DialogueAllowed) return;
            try
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                if (!monitorClip && ((DeviceUnavailable && GuideDialogue.Clock < retryAfter) || !AndroidInputReady(true))) return;
#endif
                if (DeviceUnavailable)
                {
                    if (GuideDialogue.Clock < retryAfter) return;
                    retryAfter = GuideDialogue.Clock + 4;
                    devices = Microphone.devices;
                    if (devices.Length == 0 || selected != null && Array.IndexOf(devices, selected) < 0) return;
                    selected ??= devices[0];
                    PrepareSelectedDevice();
                }
                detector ??= new GuideSpeechDetector();
                ReadReference();
#if GUIDE_WINDOWS_MIC
                if (windowsMic != null)
                {
                    if (windowsMic.Error != null) throw new InvalidOperationException();
                    if (!windowsMic.Ready) return;
                    if (continuous == null)
                    {
                        continuous = windowsMic.BeginMonitoring();
                        if (Status == Preparing) Status = "就绪";
                    }
                    if (continuous.Overrun)
                    {
                        continuous.Overrun = false;
                        DiscardStaleAudio();
                    }
                    while (continuous.Packets.TryDequeue(out var packet))
                        if (packet.Length == FrameSize) MonitorFrame(packet);
                    if (continuous.Complete) throw new InvalidOperationException();
                    return;
                }
#endif
                ReadUnityMicrophone();
            }
            catch (Exception e)
            {
                StopMonitoring();
                if (asrTurn != null || mergeUntil > 0) ResetSession();
                monitorFault = true;
                retryAfter = GuideDialogue.Clock + 4;
                Status = "监听失败，请刷新设备 · " + e.GetType().Name;
            }
        }

        void DiscardStaleAudio()
        {
            // A dropped packet can contain the correction to a provisional command.
            if (Recording || finishing || mergeUntil > 0) ResetSession();
            ResetDetector();
            waitForSilence = true;
            framePosition = resamplePhase = 0;
            resampleSum = 0;
        }

        void ReadUnityMicrophone()
        {
            double now = GuideDialogue.Clock;
            if (monitorClip == null)
            {
                Microphone.GetDeviceCaps(selected, out int lo, out int hi);
                int frequency = hi > 0 ? Mathf.Clamp(Rate, Mathf.Max(1, lo), hi) : Rate;
                monitorDevice = selected;
                monitorClip = Microphone.Start(selected, true, 2, frequency);
                if (!monitorClip || monitorClip.frequency <= 0) throw new InvalidOperationException();
                channels = new float[Math.Max(1, monitorClip.frequency / 50) * monitorClip.channels];
                lastPacket = now;
                return;
            }
            int cursor = Microphone.GetPosition(monitorDevice);
            int count = monitorClip.channels;
            int packet = channels.Length / count;
            int available = (cursor - monitorPosition + monitorClip.samples) % monitorClip.samples;
            if (cursor < 0 || (now - lastPacket > 1.5 && !Microphone.IsRecording(monitorDevice)))
                throw new InvalidOperationException();
            if (available < packet)
            {
                if (now - lastPacket > 3) throw new TimeoutException();
                return;
            }
            // Unity GetData wraps across the end of the looping clip.
            if (available > monitorClip.frequency / 2 || now - lastPacket >= 2)
            {
                monitorPosition = cursor;
                lastPacket = now;
                DiscardStaleAudio();
                return;
            }
            lastPacket = now;
            int hz = monitorClip.frequency;
            while (available >= packet)
            {
                if (!monitorClip.GetData(channels, monitorPosition)) throw new InvalidOperationException();
                monitorPosition = (monitorPosition + packet) % monitorClip.samples;
                available -= packet;
                for (int i = 0; i < channels.Length;)
                {
                    float value = 0;
                    for (int j = 0; j < count; j++) value += channels[i++];
                    value /= count;
                    // Integrate fractional source frames across packet boundaries.
                    int remaining = Rate;
                    while (remaining > 0)
                    {
                        int part = Math.Min(remaining, hz - resamplePhase);
                        resamplePhase += part;
                        resampleSum += value * part;
                        remaining -= part;
                        if (resamplePhase < hz) continue;
                        micFrame[framePosition++] = (float)(resampleSum / hz);
                        resampleSum = 0;
                        resamplePhase = 0;
                        if (framePosition == FrameSize)
                        {
                            framePosition = 0;
                            MonitorFrame(micFrame);
                        }
                    }
                }
            }
        }

        GuideReply referenceReply;
        int referenceSample;
        readonly float[] referenceBlock = new float[FrameSize];
        static float Sample(byte[] pcm, int i) =>
            (short)(pcm[2 * i] | (pcm[2 * i + 1] << 8)) / 32768f;

        void ReadReference()
        {
            var current = replyPlayer ? replyPlayer.AudibleReply : null;
            if (current == null) { referenceReply = null; return; }
            if (current != referenceReply)
            {
                referenceReply = current;
                referenceSample = current.StartSample;
            }
            int cursor = Math.Min(current.SampleCount, current.StartSample + replyPlayer.voiceSource.timeSamples);
            // Only use the PCM that has actually crossed the player cursor. 24 kHz -> 16 kHz.
            int i = Math.Max(referenceSample, cursor - GuideReply.SampleRate / 2);
            int n = 0;
            for (; i + 2 < cursor; i += 3)
            {
                float b = Sample(current.Pcm, i + 1);
                referenceBlock[n++] = (2 * Sample(current.Pcm, i) + b) / 3;
                referenceBlock[n++] = (b + 2 * Sample(current.Pcm, i + 2)) / 3;
                if (n != FrameSize) continue;
                detector.Reference(referenceBlock, 0, n);
                n = 0;
            }
            if (n > 0) detector.Reference(referenceBlock, 0, n);
            referenceSample = i;
        }
    }
}
