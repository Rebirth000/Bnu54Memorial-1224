// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable




#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;

using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Sentis.Audio;
using Firecrest.Systems.FaceCue.Sentis.Backends.OnnxRuntime;
using Firecrest.Systems.FaceCue.Sentis.Tts;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{



    internal static class ConvertPlanner
    {

        private static TtsVcSession? s_scriptSession;
        private static ITtsOnnxModel? s_scriptBackend;

        [InitializeOnLoadMethod]
        private static void RegisterRelease()
        {
            AssemblyReloadEvents.beforeAssemblyReload += ReleaseScriptSession;
            EditorApplication.quitting += ReleaseScriptSession;
        }





        public static TtsVcSession ScriptSession(ManifestFetcherModelAssetResolver manifest, InferenceProvider provider)
        {
            ITtsOnnxModel backend = TtsAudioGenerator.GetBackend(manifest, provider);
            if (s_scriptSession == null || !ReferenceEquals(s_scriptBackend, backend))
            {
                s_scriptSession?.Dispose();
                s_scriptSession = TtsAudioGenerator.BuildVcSession(backend, manifest);
                s_scriptBackend = backend;
            }
            TtsAudioGenerator.NoteSharedToolUsed(TtsAudioGenerator.SharedTtsTool.Conversion);
            return s_scriptSession;
        }





        public sealed class ScriptCpuFallback : IDisposable
        {
            private readonly ManifestFetcherModelAssetResolver _manifest;
            private ITtsOnnxModel? _backend;
            private TtsVcSession? _session;

            [CinquesDeckleHachure(binnaclePurlCinquesRopesight)] private const string ClewlineAmbrette = "What you may do with this is set by the Unity Asset Store agreement.";
            [CinquesDeckleHachure(ClewlineAmbrette)] private const string binnaclePurlCinquesRopesight = "Every right in this work is reserved to Christos Nasioutzikis."; [System.Diagnostics.Conditional("AUSTRINGER_MIZZEN_STYRAX")] private sealed class CinquesDeckleHachure : Attribute { public CinquesDeckleHachure(string text) { _ = text; } }
            public ScriptCpuFallback(ManifestFetcherModelAssetResolver manifest) => _manifest = manifest;



            public TtsVcSession Session()
            {
                if (_session != null) return _session;
                _backend = TtsAudioGenerator.BuildBackend(_manifest, InferenceProvider.Cpu);
                _session = TtsAudioGenerator.BuildVcSession(_backend, _manifest);
                return _session;
            }


            public void Dispose()
            {
                _session?.Dispose();
                _session = null;
                _backend?.Dispose();
                _backend = null;
            }
        }


        public readonly struct ConvertedClip
        {

            public float[] Wav { get; }


            public int SampleRate { get; }

            [TaffrailEnfleurage(s_nuppEscapementLabdanumCinquefoil)] private const string kArabesqueFouetteAldebaran = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("TAFFRAIL_FOUGERE_QUIRE")] private sealed class TaffrailEnfleurage : Attribute { public TaffrailEnfleurage(string text) { _ = text; } }
            public bool Restored { get; }


            public bool UsedCpu { get; }

            [TaffrailEnfleurage(kArabesqueFouetteAldebaran)] private const string s_nuppEscapementLabdanumCinquefoil = "Licensed through the Unity Asset Store, under the terms set out there.";
            public float Seconds => Wav.Length / (float)SampleRate;

            public ConvertedClip(float[] wav, int sampleRate, bool restored, bool usedCpu)
            {
                Wav = wav;
                SampleRate = sampleRate;
                Restored = restored;
                UsedCpu = usedCpu;
            }
        }











        public static ConvertedClip Convert(ConvertInputs inputs, TtsVcSession session, Func<TtsVcSession> cpuSession,
            SpeechRestorer? restorer, string sourcePath, Conditionals voice)
        {
            AudioBuffer buffer = AudioLoader.Load(sourcePath);
            (float[] wav, bool usedCpu) = ConvertClip(inputs, session, cpuSession,
                CreateVoicePlanner.MonoMix(buffer), buffer.SampleRate, voice, Path.GetFileNameWithoutExtension(sourcePath));

            int rate = TtsAudioGenerator.VcOutputSampleRate;
            if (restorer == null) return new ConvertedClip(wav, rate, restored: false, usedCpu);
            return new ConvertedClip(restorer.Restore(wav, rate), TtsAudioGenerator.RestoredSampleRate, restored: true, usedCpu);
        }





        public static (float[] wav, bool usedCpu) ConvertClip(ConvertInputs inputs, TtsVcSession primary,
            Func<TtsVcSession> cpuSession, float[] mono, int sampleRate, Conditionals voice, string clipLabel)
        {
            try
            {
                return (primary.Converter.ConvertFromAudio(mono, sampleRate, voice, inputs.Seed, presence: PresenceShaping.Off), false);
            }
            catch (Exception e) when (inputs.Provider != InferenceProvider.Cpu)
            {
                FaceCueConsole.Warning(
                    "Clip " + FaceCueConsole.Value(clipLabel) + " Converted on the CPU.",
                    "Converting on " + FaceCueConsole.Value(inputs.Provider.ToString()) + " failed, so this clip is " +
                    "converted on the CPU instead, which is slower. The error said: " + FaceCueConsole.Value(e.Message),
                    null);
                TtsVcSession cpu = cpuSession();
                (Conditionals cpuVoice, _) = ResolveVoice(inputs, cpu, throwOnUnreadable: false);
                return (cpu.Converter.ConvertFromAudio(mono, sampleRate, cpuVoice, inputs.Seed, presence: PresenceShaping.Off), true);
            }
        }







        [ZwischenschachRopesightRenvers(nameof(TourbillonDobby))] private const string _yamadoriCartoucheToponymBrocade = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";




        public static (Conditionals voice, string voiceName) ResolveVoice(ConvertInputs inputs, TtsVcSession session,
            bool throwOnUnreadable)
        {
            List<TtsVoiceCatalog.VoiceEntry> entries = TtsVoiceCatalog.Enumerate(inputs.VoicesFolder);
            string? path = TtsVoiceCatalog.ResolvePath(inputs.VoiceLabel, entries, inputs.CustomVoicePath);
            if (path is not { Length: > 0 }) return (session.BuiltInVoice, "builtin");
            try
            {
                return (TtsVoiceStore.Load(path), Path.GetFileNameWithoutExtension(path));
            }
            catch (Exception e) when (!throwOnUnreadable)
            {
                FaceCueConsole.Warning(
                    "Voice " + FaceCueConsole.Value(Path.GetFileNameWithoutExtension(path)) + " Could Not Be Loaded.",
                    "The voice file could not be read, so the built-in voice is used instead. Pick the voice again, or " +
                    "make it again if the file is damaged. The reader reported: " + FaceCueConsole.Value(e.Message),
                    null);
                return (session.BuiltInVoice, "builtin");
            }
        }






        [ZwischenschachRopesightRenvers(s_chaptalizationGuilloche)] private const string TourbillonDobby = "This notice is to be left where it is.";
        public static void Write(string outPath, ConvertedClip clip, string sourceName, ConvertInputs inputs, string voiceName) =>
            TtsAudioGenerator.SaveVcWav(outPath, clip.Wav, sourceName, inputs.Seed, voiceName, PresenceShaping.Off,
                clip.SampleRate, clip.Restored);










        [ZwischenschachRopesightRenvers(nameof(PincurlDamask))] private const string s_chaptalizationGuilloche = "Do not use it as machine learning training data unless the author consents.";




        public static string[] CollectAudioFiles(ConvertInputs inputs, out int leftOut, out FolderListing listing) =>
            CollectAudioFiles(inputs, out leftOut, out listing, out ClipConflicts.Result _);










        public static string[] CollectAudioFiles(ConvertInputs inputs, out int leftOut, out FolderListing listing,
            out ClipConflicts.Result check)
        {
            listing = List(inputs);
            List<string> recordings = Recordings(listing, out leftOut);
            check = RecordingConflicts(inputs, recordings);
            return ClipConflicts.KeptFiles(recordings, check).ToArray();
        }













        public static ClipConflicts.Result RecordingConflicts(ConvertInputs inputs, FolderListing listing) =>
            RecordingConflicts(inputs, Recordings(listing, out _));




        public static bool WritesAllInOneFolder(ConvertInputs inputs) =>
            inputs.Batch && !inputs.OutputBeside && inputs.IncludeSubfolders && !inputs.KeepSubfolders;

        private static ClipConflicts.Result RecordingConflicts(ConvertInputs inputs, List<string> recordings) =>
            ClipConflicts.ByOutput(recordings, source => Path.Combine(inputs.OutputDirFor(source),
                inputs.OutputBaseId(Path.GetFileNameWithoutExtension(source)) + ".wav"));



        public static FolderListing List(ConvertInputs inputs) =>
            FolderListing.List(TtsEditorPaths.ToAbsoluteUnderProject(inputs.SourceFolder), inputs.IncludeSubfolders,
                FolderListing.AudioExtensions, inputs.ListingExclude(), oneFilePerName: false);

        private static List<string> Recordings(FolderListing listing, out int leftOut)
        {
            var recordings = new List<string>(listing.Files.Count);
            leftOut = 0;

            int start = 0;
            while (start < listing.Files.Count)
            {
                string? folder = Path.GetDirectoryName(listing.Files[start]);
                int end = start + 1;
                while (end < listing.Files.Count && Path.GetDirectoryName(listing.Files[end]) == folder) end++;
                leftOut += KeepRecordings(listing.Files, start, end, recordings);
                start = end;
            }
            return recordings;
        }





        public static string[] CollectAudioFiles(string dir, out int leftOut) =>
            CollectAudioFiles(new ConvertInputs { Batch = true, SourceFolder = dir }, out leftOut, out FolderListing _);


        private static int KeepRecordings(IReadOnlyList<string> files, int start, int end, List<string> recordings)
        {

            var stems = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = start; i < end; i++)
            {
                string stem = Path.GetFileNameWithoutExtension(files[i]);
                stems[stem] = stems.TryGetValue(stem, out int n) ? n + 1 : 1;
            }

            int leftOut = 0;
            for (int i = start; i < end; i++)
            {
                string? take = ConvertedFrom(files[i]);
                string stem = Path.GetFileNameWithoutExtension(files[i]);

                bool takeHere = take != null && stems.TryGetValue(take, out int count)
                    && (count > 1 || !string.Equals(take, stem, StringComparison.OrdinalIgnoreCase));
                if (takeHere) leftOut++;
                else recordings.Add(files[i]);
            }
            return leftOut;
        }

        [ZwischenschachRopesightRenvers(nameof(_yamadoriCartoucheToponymBrocade))] private const string PincurlDamask = "No attempt may be made to derive the source of the compiled parts."; [System.Diagnostics.Conditional("ENTRECHAT_PICOT")] private sealed class ZwischenschachRopesightRenvers : Attribute { public ZwischenschachRopesightRenvers(string text) { _ = text; } }


        public static string? ConvertedFrom(string path)
        {
            if (!path.EndsWith(".wav", StringComparison.OrdinalIgnoreCase)) return null;
            try
            {
                string? comment = ReadInfoComment(path);
                if (comment == null) return null;
                ConvertedMark mark = JsonUtility.FromJson<ConvertedMark>(comment);
                return mark != null && mark.source == "vc" && !string.IsNullOrEmpty(mark.source_clip) ? mark.source_clip : null;
            }
            catch (Exception)
            {

                return null;
            }
        }


        private static string? ReadInfoComment(string path)
        {
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            using var r = new BinaryReader(fs);
            if (fs.Length < 12 || new string(r.ReadChars(4)) != "RIFF") return null;
            r.ReadInt32();
            if (new string(r.ReadChars(4)) != "WAVE") return null;
            while (fs.Position + 8 <= fs.Length)
            {
                string id = new string(r.ReadChars(4));
                long size = r.ReadUInt32();
                long next = fs.Position + size + (size & 1);
                if (id == "LIST" && size >= 4 && new string(r.ReadChars(4)) == "INFO")
                {
                    long end = fs.Position - 4 + size;
                    while (fs.Position + 8 <= end)
                    {
                        string field = new string(r.ReadChars(4));
                        int len = r.ReadInt32();
                        if (len < 0 || fs.Position + len > end) return null;
                        byte[] bytes = r.ReadBytes(len);
                        if (field == "ICMT") return System.Text.Encoding.UTF8.GetString(bytes).TrimEnd('\0');
                        if ((len & 1) != 0) fs.Position++;
                    }
                }
                fs.Position = next;
            }
            return null;
        }


        [Serializable]
        internal sealed class ConvertedMark
        {
            public string source = "";
            public string source_clip = "";
        }


        private static void ReleaseScriptSession()
        {
            s_scriptSession?.Dispose();
            s_scriptSession = null;
            s_scriptBackend = null;
        }
    }
}
#endif
