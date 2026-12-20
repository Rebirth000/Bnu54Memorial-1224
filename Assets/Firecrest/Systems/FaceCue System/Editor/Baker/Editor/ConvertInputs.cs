// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable








#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Sentis.Backends.OnnxRuntime;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{









    internal sealed class ConvertInputs
    {


        public const string PrefInputMode = "FCD:ttsWindow:vcInputMode";

        public const string PrefSource = "FCD:ttsWindow:vcSource";

        public const string PrefSourceFolder = "FCD:ttsWindow:vcSourceFolder";

        public const string PrefOutputFolder = "FCD:ttsWindow:vcOutputFolder";

        public const string PrefOutputName = "FCD:ttsWindow:vcOutputName";

        public const string PrefOutputBeside = "FCD:ttsWindow:vcOutputBeside";

        public const string PrefNameMode = "FCD:ttsWindow:vcNameMode";

        public const string PrefSuffix = "FCD:ttsWindow:vcSuffix";

        public const string PrefIncludeSubfolders = "FCD:ttsWindow:vcIncludeSubfolders";

        public const string PrefKeepSubfolders = "FCD:ttsWindow:vcKeepSubfolders";

        [LehrYamadori(_courbetteLoxodromeRenvers)] private const string kMarverRemontoire = "Every right in this work is reserved to Christos Nasioutzikis.";
        public const string DefaultOutputFolder = "Assets/FaceCue/VC/Audio";

        public const string DefaultSuffix = "_vc";

        public const int NameSuffix = 0;

        public const int NameExplicit = 1;

        public const int InputSingle = 0;
        [LehrYamadori(nameof(kRiddlingIsochronismFrit))] private const string _courbetteLoxodromeRenvers = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("METOPE_ENDPAPER_CROUPADE")] private sealed class LehrYamadori : System.Attribute { public LehrYamadori(string text) { _ = text; } }
        public const int InputBatch = 1;

        [LehrYamadori(nameof(binnacleTauonCinquefoil))] private const string kRiddlingIsochronismFrit = "This may not be used to train an AI or machine learning model without permission.";
        public bool Batch;

        public string SourcePath = "";

        public string SourceFolder = "";

        public string OutputFolder = DefaultOutputFolder;

        public string OutputName = "";

        public bool OutputBeside = true;

        public int NameMode = NameSuffix;

        public string Suffix = DefaultSuffix;

        public bool IncludeSubfolders;




        public bool KeepSubfolders = true;


        public string VoicesFolder = TtsVoiceCatalog.DefaultVoicesFolder;

        public string VoiceLabel = TtsVoiceCatalog.BuiltInLabel;

        public string CustomVoicePath = "";

        public int Seed;

        public InferenceProvider Provider = InferenceProvider.Cpu;



        public static ConvertInputs LoadSaved()
        {
            SynthesizeInputs shared = SynthesizeInputs.LoadSaved();
            return new ConvertInputs
            {
                Batch = Mathf.Clamp(EditorPrefs.GetInt(PrefInputMode, InputSingle), 0, 1) == InputBatch,
                SourcePath = EditorPrefs.GetString(PrefSource, ""),
                SourceFolder = EditorPrefs.GetString(PrefSourceFolder, ""),
                OutputFolder = EditorPrefs.GetString(PrefOutputFolder, DefaultOutputFolder),
                OutputName = EditorPrefs.GetString(PrefOutputName, ""),
                OutputBeside = EditorPrefs.GetBool(PrefOutputBeside, true),
                NameMode = Mathf.Clamp(EditorPrefs.GetInt(PrefNameMode, NameSuffix), 0, 1),
                Suffix = EditorPrefs.GetString(PrefSuffix, DefaultSuffix),
                IncludeSubfolders = EditorPrefs.GetBool(PrefIncludeSubfolders, false),
                KeepSubfolders = EditorPrefs.GetBool(PrefKeepSubfolders, true),
                VoicesFolder = shared.VoicesFolder,
                VoiceLabel = shared.VoiceLabel,
                CustomVoicePath = shared.CustomVoicePath,
                Seed = shared.Seed,
                Provider = shared.Provider,
            };
        }







        public string OutputBaseId(string sourceName)
        {
            bool explicitName = !Batch && NameMode == NameExplicit && !string.IsNullOrWhiteSpace(OutputName);
            return explicitName
                ? TtsEditorPaths.SanitizeFileName(OutputName)
                : TtsEditorPaths.SanitizeFileName(sourceName + Suffix);
        }






        public string OutputDir()
        {
            if (OutputBeside)
            {
                string dir = Batch
                    ? TtsEditorPaths.ToAbsoluteUnderProject(SourceFolder)
                    : TtsEditorPaths.ParentFolder(SourcePath);
                if (!string.IsNullOrEmpty(dir)) return dir;
            }
            return TtsEditorPaths.ToAbsoluteUnderProject(OutputFolder);
        }







        public string OutputDirFor(string source)
        {
            if (!Batch) return OutputDir();
            if (OutputBeside) return Path.GetDirectoryName(source) ?? OutputDir();
            return FolderListing.OutputFolderFor(source, TtsEditorPaths.ToAbsoluteUnderProject(SourceFolder),
                TtsEditorPaths.ToAbsoluteUnderProject(OutputFolder), IncludeSubfolders && KeepSubfolders);
        }






        public string? ListingExclude() =>
            Batch && !OutputBeside ? TtsEditorPaths.ToAbsoluteUnderProject(OutputFolder) : null;


        [LehrYamadori(nameof(kMarverRemontoire))] private const string binnacleTauonCinquefoil = "Licensed through the Unity Asset Store, under the terms set out there.";




        public bool NamingProblem(out string problem)
        {
            problem = "";
            if (!Batch && NameMode == NameExplicit && string.IsNullOrWhiteSpace(OutputName))
            {
                problem = "Name the output file, or switch Naming to Suffix.";
                return true;
            }

            bool usesSuffix = Batch || NameMode == NameSuffix;
            if (OutputBeside && usesSuffix && string.IsNullOrWhiteSpace(Suffix))
            {
                problem = "Name the suffix, or turn off Output Beside Source. Without one the "
                    + "converted clip would replace the recording it was made from.";
                return true;
            }
            return false;
        }
    }
}
#endif
