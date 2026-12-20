// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




















#if UNITY_EDITOR && FACECUE_OVRLIPSYNC
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Sentis.Polish;

using Debug = UnityEngine.Debug;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{








    internal static class CrudeVisemeBaker
    {


        [InitializeOnLoadMethod]
        private static void RegisterHook() => CrudeVisemeBakerHook.Extract = Extract;


        public const int FrameSize = 1024;



        private const float ActivationThreshold = 0.02f;



        private static string[] s_visemeByModel;
        private static float[] s_scaleByModel;







        public static List<VisemeInterval> Extract(float[] mono48k, bool verbose = false)
        {
            EnsureMapping();

            if (mono48k == null || mono48k.Length == 0)
                return new List<VisemeInterval>();

            OVRLipSync.Result init = OVRLipSync.Initialize(CrudeVisemeBakerHook.SampleRate, FrameSize);
            if (init != OVRLipSync.Result.Success)
                throw new InvalidOperationException(
                    $"OVRLipSync.Initialize failed (rc={init}, sr={CrudeVisemeBakerHook.SampleRate}, buf={FrameSize}). " +
                    "Verify the OVRLipSync native plugin is present in the project.");

            uint context = 0;
            OVRLipSync.Result ctxResult = OVRLipSync.CreateContext(
                ref context, OVRLipSync.ContextProviders.Enhanced, CrudeVisemeBakerHook.SampleRate, false);
            if (ctxResult != OVRLipSync.Result.Success)
                throw new InvalidOperationException(
                    $"OVRLipSync.CreateContext failed (rc={ctxResult}).");

            var perFrame = new List<string>();
            var delays = new List<int>();

            try
            {
                OVRLipSync.ResetContext(context);

                var frame = new OVRLipSync.Frame();
                var chunk = new float[FrameSize];

                for (int i = 0; i < mono48k.Length; i += FrameSize)
                {
                    int len = Math.Min(FrameSize, mono48k.Length - i);
                    Array.Copy(mono48k, i, chunk, 0, len);

                    if (len < FrameSize) Array.Clear(chunk, len, FrameSize - len);

                    OVRLipSync.ProcessFrame(context, chunk, frame, stereo: false);

                    perFrame.Add(DominantViseme(frame.Visemes));
                    if (frame.frameDelay > 0) delays.Add(frame.frameDelay);
                }
            }
            finally
            {
                OVRLipSync.DestroyContext(context);
            }





            double shiftMs = Median(delays);

            List<VisemeInterval> intervals = Collapse(perFrame, shiftMs);

            if (verbose)
                Debug.Log($"[CrudeVisemeBaker] {perFrame.Count} frames -> {intervals.Count} intervals " +
                          FormattableString.Invariant($"(frameDelay median {shiftMs:F1} ms)."));

            return intervals;
        }






        private static string DominantViseme(float[] weights)
        {
            int n = Math.Min(weights.Length, s_visemeByModel.Length);
            string bestV = null;
            float bestScaled = 0f;
            for (int m = 0; m < n; m++)
            {
                string v = s_visemeByModel[m];
                if (v == null) continue;
                float w = weights[m];
                if (w <= ActivationThreshold) continue;
                w *= s_scaleByModel[m];
                if (w > bestScaled)
                {
                    bestScaled = w;
                    bestV = v;
                }
            }
            return bestV;
        }




        private static List<VisemeInterval> Collapse(List<string> perFrame, double shiftMs)
        {
            double frameDurMs = 1000.0 * FrameSize / CrudeVisemeBakerHook.SampleRate;
            var intervals = new List<VisemeInterval>();
            string cur = null;
            int runStart = 0;

            void Flush(int endFrame)
            {
                if (cur == null) return;
                double startMs = Math.Max(0.0, runStart * frameDurMs - shiftMs);
                double endMs = Math.Max(0.0, endFrame * frameDurMs - shiftMs);
                if (endMs > startMs)
                    intervals.Add(new VisemeInterval(cur, startMs / 1000.0, endMs / 1000.0));
            }

            for (int i = 0; i < perFrame.Count; i++)
            {
                if (perFrame[i] != cur)
                {
                    Flush(i);
                    cur = perFrame[i];
                    runStart = i;
                }
            }
            Flush(perFrame.Count);
            return intervals;
        }



        private static double Median(List<int> values)
        {
            if (values.Count == 0) return 0.0;
            values.Sort();
            int mid = values.Count / 2;
            if (values.Count % 2 == 1) return values[mid];
            return (values[mid - 1] + values[mid]) / 2.0;
        }





        private static void EnsureMapping()
        {
            if (s_visemeByModel != null) return;

            VisemeSourceMappingRaw raw = VisemeSourceMappingRaw.CreateDefault();

            var byLabel = new Dictionary<string, VisemeSourceMappingEntryRaw>(StringComparer.OrdinalIgnoreCase);
            foreach (VisemeSourceMappingEntryRaw entry in raw.mappings)
            {
                if (!string.IsNullOrEmpty(entry.model)) byLabel[entry.model] = entry;
            }

            string[] labels = Enum.GetNames(typeof(OVRLipSync.Viseme));
            s_visemeByModel = new string[labels.Length];
            s_scaleByModel = new float[labels.Length];
            for (int i = 0; i < labels.Length; i++)
            {
                if (byLabel.TryGetValue(labels[i], out VisemeSourceMappingEntryRaw entry)
                    && !entry.skip && !string.IsNullOrEmpty(entry.viseme))
                {
                    s_visemeByModel[i] = entry.viseme;
                    s_scaleByModel[i] = entry.scale > 0f ? entry.scale : 1f;
                }
                else
                {
                    s_visemeByModel[i] = null;
                    s_scaleByModel[i] = 0f;
                }
            }
        }
    }
}
#endif
