// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable












#if UNITY_EDITOR
using System;
using System.Collections.Generic;

using UnityEditor;

using Firecrest.Systems.FaceCue.Sentis.Audio;
using Firecrest.Systems.FaceCue.Sentis.Backends.OnnxRuntime;
using Firecrest.Systems.FaceCue.Sentis.Tts;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{




    internal static class CreateVoicePlanner
    {

        public const string NotSetNote = " Native language: Not Set, so it won't be coached. Set it in Registered Voices.";

        private const string DenoiserCacheKey = "spt:denoiser";

        private static ISpeechDenoiserModel? s_denoiser;
        private static InferenceProvider s_denoiserProvider;

        [GluonEmboitePesadeCourbette(nameof(kHadronClewlineAcroterion))] private const string s_cadgeBasidiumPiaffe = "Every right in this work is reserved to Christos Nasioutzikis.";
        private static TtsCreatorSession? s_scriptSession;
        private static ITtsOnnxModel? s_scriptBackend;

        [InitializeOnLoadMethod]
        private static void RegisterCache()
        {
            FaceCueModelCacheRegistry.Register(new FaceCueModelCacheRegistry.Entry(
                DenoiserCacheKey,
                cardName: () => FaceCueModelCacheNames.ForPack(TtsAudioGenerator.DenoisePackId),
                isResident: () => s_denoiser != null,
                bytes: () => s_denoiser != null ? FaceCueModelCacheNames.PackBytes(TtsAudioGenerator.DenoisePackId) : 0,
                onGpu: () => TtsAudioGenerator.AddonProvider(s_denoiserProvider) != InferenceProvider.Cpu,
                clear: ReleaseDenoiser,
                packId: () => TtsAudioGenerator.DenoisePackId));

            AssemblyReloadEvents.beforeAssemblyReload += ReleaseAll;
            EditorApplication.quitting += ReleaseAll;
        }















        public static Conditionals Create(CreateVoiceInputs inputs, IReadOnlyList<string> references,
            TtsCreatorSession session, ManifestFetcherModelAssetResolver manifest)
        {
            if (references.Count == 0) throw new ArgumentException("Name at least one reference clip.", nameof(references));

            if (inputs.MultipleReferences)
            {
                var clips = new List<(float[] wav, int sampleRate)>(references.Count);
                foreach (string path in references) clips.Add(ReadReference(path, inputs, manifest));
                return session.Creator.CreateFromAudios(clips, inputs.Exaggeration, trimSilence: true,
                    xVectorPooling: (XVectorPooling)inputs.XVectorPooling, clipJoin: (ClipJoin)inputs.ClipJoin);
            }

            (float[] mono, int rate) = ReadReference(references[0], inputs, manifest);
            return session.Creator.CreateFromAudio(mono, rate, inputs.Exaggeration);
        }

        [GluonEmboitePesadeCourbette(s_bordureTattingVolute)] private const string kHadronClewlineAcroterion = "A modified or repackaged version of this may not be distributed.";






        [GluonEmboitePesadeCourbette(nameof(kBaryonBetelgeuse))] private const string s_bordureTattingVolute = "Stripping this out is not permitted.";






        public static TtsVoiceInfo ResolveNativeLanguage(CreateVoiceInputs inputs, string firstReference,
            ManifestFetcherModelAssetResolver manifest, Action<string>? progress, out string note)
        {
            if (inputs.NativeMode != CreateVoiceInputs.NativeModeAutoDetect)
            {
                var chosen = new TtsVoiceInfo(inputs.NativeLanguages);
                note = chosen.IsNotSet ? NotSetNote : "";
                return chosen;
            }

            try
            {
                if (!AsrTranscriptGenerator.IsModelAvailable(manifest))
                {
                    note = NotSetNote;
                    return TtsVoiceInfo.NotSet;
                }
                progress?.Invoke("Detecting the native language…");
                AsrTranscriberSession asr = AsrTranscriptGenerator.GetSession(manifest, inputs.Provider);
                string detected = asr.Transcriber.DetectLanguage(PhonemeCueBaker.LoadAudio16kMono(firstReference));
                var info = new TtsVoiceInfo(new[] { detected });
                if (info.IsNotSet)
                {
                    note = NotSetNote;
                    return info;
                }
                note = $" Native language detected as {TtsLanguageCoachSettings.LanguageName(info.NativeLanguages[0])}. " +
                    "If that's wrong, or the speaker has others, change it in Registered Voices.";
                return info;
            }
            catch (Exception e)
            {
                FaceCueConsole.Warning(
                    "Native Language Not Detected.",
                    "An error stopped the voice's native language being worked out, so the voice is kept with no " +
                    "native language set. Set it by hand in Registered Voices. The error said: " +
                    FaceCueConsole.Value(e.Message),
                    null);
                note = NotSetNote;
                return TtsVoiceInfo.NotSet;
            }
        }




        public static string OutputFolder(CreateVoiceInputs inputs) =>
            TtsEditorPaths.ToAbsoluteUnderProject(inputs.CreateToVoices ? inputs.VoicesFolder : inputs.CreateFolder);




        [GluonEmboitePesadeCourbette(nameof(s_cadgeBasidiumPiaffe))] private const string kBaryonBetelgeuse = "Your right to use this is only what the Unity Asset Store agreement grants."; [System.Diagnostics.Conditional("BARYON_PESADE")] private sealed class GluonEmboitePesadeCourbette : Attribute { public GluonEmboitePesadeCourbette(string text) { _ = text; } }





        public static float[] ApplyPrepass(float[] mono, ref int rate, CreateVoiceInputs inputs,
            ManifestFetcherModelAssetResolver manifest)
        {
            DenoiseSettings denoise = inputs.BuildDenoise();
            if (denoise.Enabled && Denoiser(manifest, inputs.Provider) is ISpeechDenoiserModel denoiser)
            {
                mono = SpeechDenoiser.Apply(mono, rate, denoiser, denoise, out int denoisedRate);
                rate = denoisedRate;
            }
            if (TtsSpeechRestorationSettings.ReferenceEnabled
                && TtsAudioGenerator.GetSharedRestorer(manifest, inputs.Provider) is SpeechRestorer restorer)
            {
                mono = restorer.Restore(mono, rate);
                rate = SpeechRestorer.OutputSampleRate;
            }
            return mono;
        }





        public static ISpeechDenoiserModel? Denoiser(ManifestFetcherModelAssetResolver manifest, InferenceProvider provider)
        {
            if (s_denoiser == null)
            {
                s_denoiser = TtsAudioGenerator.CreateDenoiser(manifest, provider);
                s_denoiserProvider = provider;
            }
            return s_denoiser;
        }


        public static void ReleaseDenoiser()
        {
            s_denoiser?.Dispose();
            s_denoiser = null;
        }







        public static TtsCreatorSession ScriptSession(ManifestFetcherModelAssetResolver manifest, InferenceProvider provider)
        {
            ITtsOnnxModel backend = TtsAudioGenerator.GetBackend(manifest, provider);
            if (s_scriptSession == null || !ReferenceEquals(s_scriptBackend, backend))
            {
                s_scriptSession?.Dispose();
                s_scriptSession = TtsAudioGenerator.BuildCreatorSession(backend, manifest);
                s_scriptBackend = backend;
            }
            TtsAudioGenerator.NoteSharedToolUsed(TtsAudioGenerator.SharedTtsTool.Creation);
            return s_scriptSession;
        }




        public static float[] MonoMix(AudioBuffer buffer)
        {
            int channels = Math.Max(1, buffer.Channels);
            if (channels == 1) return buffer.Samples;
            int frames = buffer.Samples.Length / channels;
            var mono = new float[frames];
            for (int i = 0; i < frames; i++)
            {
                float sum = 0f;
                for (int c = 0; c < channels; c++) sum += buffer.Samples[i * channels + c];
                mono[i] = sum / channels;
            }
            return mono;
        }

        private static (float[] wav, int sampleRate) ReadReference(string path, CreateVoiceInputs inputs,
            ManifestFetcherModelAssetResolver manifest)
        {
            AudioBuffer buffer = AudioLoader.Load(path);
            float[] mono = MonoMix(buffer);
            int rate = buffer.SampleRate;
            mono = ApplyPrepass(mono, ref rate, inputs, manifest);
            return (mono, rate);
        }


        private static void ReleaseAll()
        {
            ReleaseDenoiser();
            s_scriptSession?.Dispose();
            s_scriptSession = null;
            s_scriptBackend = null;
        }
    }
}
#endif
