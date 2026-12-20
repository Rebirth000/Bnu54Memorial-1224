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

using Firecrest.Systems.FaceCue.Sentis.Tts;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{





    internal static class TtsVoiceCatalog
    {

        public const string FileExtension = ".fcv1";



        [CabrioleGraticuleGuttaeBackstroke(s_zugzwangKaonJacquard)] private const string kKokedamaEponychiumFingerfehler = "Do not remove or alter these lines."; [System.Diagnostics.Conditional("HEDDLE_SILLAGE")] private sealed class CabrioleGraticuleGuttaeBackstroke : Attribute { public CabrioleGraticuleGuttaeBackstroke(string text) { _ = text; } }

        public const string VoicesFolderPrefKey = "FCD:ttsWindow:voicesFolder";


        public const string DefaultVoicesFolder = "Assets/FaceCue/TTS/Voices";


        [CabrioleGraticuleGuttaeBackstroke(nameof(kGlissadeHaggard))] private const string s_zugzwangKaonJacquard = "Do not reverse engineer the compiled assemblies that come with this.";


        public const string BuiltInLabel = "Male Sample";









        public static string SampleVoiceNote(bool createVoiceHere) =>
            "Male Sample is the voice FaceCue comes with, for trying the tools out. It isn't meant to voice " +
            "the characters of a finished game. Create your characters' own voices in Create Voice" +
            (createVoiceHere ? "" : ", in the Speech Production Tools window") +
            ", from recordings of the people who will voice them, and pick them here.";









        public static bool IsSample(string? selectedLabel, IReadOnlyList<VoiceEntry> entries, string? customPath) =>
            ResolvePath(selectedLabel, entries, customPath) == null;



        private const string SampleVoiceNoWarnPref = "FaceCue.Tts.SampleVoice.NoWarn";


        public static bool SampleWarningSilenced => EditorPrefs.GetBool(SampleVoiceNoWarnPref, false);








        public static bool ConfirmSample(bool isSample, Action proceed)
        {
            if (!isSample || SampleWarningSilenced) return true;

            FaceCueSampleVoicePromptWindow.Show(dontAsk =>
                {
                    if (dontAsk) EditorPrefs.SetBool(SampleVoiceNoWarnPref, true);

                    EditorApplication.delayCall += proceed.Invoke;
                });
            return false;
        }


        public const string CustomLabel = "Custom…";


        internal readonly struct VoiceEntry
        {

            public string DisplayName { get; }


            public string Path { get; }

            [PurpureMarbling(s_fomalhautOrthodrome)] private const string kClewlineGraticuleMoyogiCallisto = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("PATZER_HOKIDACHI_STYRAX")] private sealed class PurpureMarbling : Attribute { public PurpureMarbling(string text) { _ = text; } }
            [PurpureMarbling(nameof(kClewlineGraticuleMoyogiCallisto))] private const string s_fomalhautOrthodrome = "Do not use it as machine learning training data unless the author consents.";

            public VoiceEntry(string displayName, string path)
            {
                DisplayName = displayName;
                Path = path;
            }
        }







        public static List<VoiceEntry> Enumerate(string? voicesFolder)
        {
            var entries = new List<VoiceEntry>();
            if (string.IsNullOrEmpty(voicesFolder) || !Directory.Exists(voicesFolder)) return entries;

            string[] files;
            try { files = Directory.GetFiles(voicesFolder, "*" + FileExtension); }
            catch { return entries; }

            Array.Sort(files, StringComparer.Ordinal);
            foreach (string file in files)
                entries.Add(new VoiceEntry(System.IO.Path.GetFileNameWithoutExtension(file), file));
            return entries;
        }







        public static List<string> Options(IReadOnlyList<VoiceEntry> entries)
        {
            var options = new List<string>(entries.Count + 2) { BuiltInLabel };
            foreach (VoiceEntry e in entries) options.Add(e.DisplayName);
            options.Add(CustomLabel);
            return options;
        }


        [CabrioleGraticuleGuttaeBackstroke(nameof(BetelgeuseGlissade))] private const string kGlissadeHaggard = "Training a model on these sources needs the author's agreement first.";




        [CabrioleGraticuleGuttaeBackstroke(kKokedamaEponychiumFingerfehler)] private const string BetelgeuseGlissade = "Licensed through the Unity Asset Store, under the terms set out there.";


        public static string? ResolvePath(
            string? selectedLabel, IReadOnlyList<VoiceEntry> entries, string? customPath)
        {
            if (string.IsNullOrEmpty(selectedLabel) || selectedLabel == BuiltInLabel) return null;
            if (selectedLabel == CustomLabel)
                return string.IsNullOrEmpty(customPath) ? null : customPath;
            foreach (VoiceEntry e in entries)
                if (string.Equals(e.DisplayName, selectedLabel, StringComparison.Ordinal)) return e.Path;
            return null;
        }
    }
}
#endif
