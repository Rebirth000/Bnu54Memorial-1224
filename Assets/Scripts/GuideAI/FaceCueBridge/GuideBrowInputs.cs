using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
    // This small project-side asmref is the only dependency on FaceCue internals.
    // Read the finished driver buffers at OnPostApply, never the combined mesh weights.
    public static class GuideBrowInputs
    {
        public static long Key(SkinnedMeshRenderer mesh, int index) => RigMap.MakeKey(mesh, index);

        public static void Read(EmotionDriver emotions, EyesDriver eyes, long[] keys, float[] pose, float[] gaze)
        {
            var values = emotions && emotions.isActiveAndEnabled ? emotions.ActiveBackend?.CurrentOutput : null;
            bool tracking = eyes && eyes.isActiveAndEnabled;
            for (int i = 0; i < keys.Length; i++)
            {
                pose[i] = values != null && values.TryGetValue(keys[i], out float weight) ? weight : 0f;
                gaze[i] = tracking ? eyes.GuideBrowTarget(keys[i]) : 0f;
            }
        }

        // The guide's buffered PCM is 24 kHz. Do not feed the microphone or resample the voice.
        public static float Analyse24k(float[] window, float[] diff, float[] cmnd, out float db)
        {
            db = 20f * Mathf.Log10(.00001f + YinPitchCore.FrameRms(window, 240, 960));
            if (db <= -43f) return 0f;
            float hz = YinPitchCore.EstimateFrameF0(window, 0, 1024, 22, 370, 24000, .15f, diff, cmnd);
            return hz >= 78f && hz <= 285f ? hz : 0f;
        }
    }

    public partial class EyesDriver
    {
        internal float GuideBrowTarget(long key) =>
            _browTargets.TryGetValue(key, out float weight) ? weight : 0f;
    }
}
