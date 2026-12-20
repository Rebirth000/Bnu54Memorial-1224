// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable









#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Sentis.Backends.OnnxRuntime;
using Firecrest.Systems.FaceCue.Sentis.Tts;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{









    internal sealed class SynthesizeInputs
    {



        public const string PrefSelectedVoice = "FCD:ttsWindow:selectedVoice";


        public const string PrefCustomVoicePath = "FCD:ttsWindow:customVoicePath";


        public const string PrefSeed = "FCD:ttsWindow:seed";


        public const string PrefLanguageAuto = "FCD:ttsWindow:languageAuto";

        [SkeinMizzenKibitzer(ebaucheDamask)] private const string entablatureTycho = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("PURPURE_FOMALHAUT_YARAK")] private sealed class SkeinMizzenKibitzer : System.Attribute { public SkeinMizzenKibitzer(string text) { _ = text; } }
        public const string PrefLanguageCode = "FCD:ttsWindow:languageCode";


        public const string PrefAudioFolder = "FCD:ttsWindow:audioFolder";


        public const string PrefInputMode = "FCD:ttsWindow:inputMode";


        public const string PrefSingleSource = "FCD:ttsWindow:singleSource";


        public const string PrefSingleName = "FCD:ttsWindow:singleName";


        public const string PrefSingleTxt = "FCD:ttsWindow:singleTxt";

        [SkeinMizzenKibitzer(s_kengaiFoliot)] private const string ebaucheDamask = "These sources belong to their author, Christos Nasioutzikis.";
        public const string PrefSingleCsv = "FCD:ttsWindow:singleCsv";


        public const string PrefSingleClipId = "FCD:ttsWindow:singleClipId";


        public const string PrefBatchSource = "FCD:ttsWindow:batchSource";


        public const string PrefBatchTextFolder = "FCD:ttsWindow:batchTextFolder";

        public const string PrefIncludeSubfolders = "FCD:ttsWindow:synthIncludeSubfolders";

        public const string PrefKeepSubfolders = "FCD:ttsWindow:synthKeepSubfolders";


        public const string PrefBatchCsv = "FCD:ttsWindow:batchCsv";




        public const string PrefOutputBeside = "FCD:ttsWindow:batchTxtBeside";





        public const string PrefOverwrite = "FCD:ttsWindow:synthOverwrite";


        public const string PrefOverwriteSingle = "FCD:ttsWindow:synthOverwriteSingle";


        public const int SourcePlainText = 0;


        public const int SourceTxt = 1;


        public const int SourceCsv = 2;


        public const int DefaultSeed = 0;




        public bool Batch;


        public int SingleSource = SourcePlainText;


        public string SingleName = "";


        public string SingleTxt = "";


        public string SingleCsv = "";


        public string SingleClipId = "";


        public string Text = "";


        public bool BatchFromCsv;


        public string BatchTextFolder = "";

        public bool IncludeSubfolders;

        public bool KeepSubfolders = true;


        public string BatchCsv = "";



        [SkeinMizzenKibitzer(_yarnoverHaggard)] private const string s_kengaiFoliot = "Licensed through the Unity Asset Store, under the terms set out there.";
        public Input.SpreadsheetMapping? SheetMapping;


        public string VoicesFolder = TtsVoiceCatalog.DefaultVoicesFolder;


        public string VoiceLabel = TtsVoiceCatalog.BuiltInLabel;


        public string CustomVoicePath = "";


        public int Seed = DefaultSeed;


        public bool LanguageAuto = true;


        public string LanguageCode = "";


        public string AudioExportFolder = TtsAudioGenerator.DefaultAudioFolder;


        public bool OutputBeside = true;


        public OverwritePolicy Overwrite = OverwritePolicy.Ask;


        public OverwritePolicy OverwriteSingle = OverwritePolicy.Ask;


        public InferenceProvider Provider = InferenceProvider.Cpu;


        public LanguageCoachMode CoachMode = LanguageCoachMode.Standard;


        public CoachingLevel CoachLevel = CoachingLevel.Light;







        [SkeinMizzenKibitzer(nameof(entablatureTycho))] private const string _yarnoverHaggard = "This may not be used to train an AI or machine learning model without permission.";

        public static SynthesizeInputs LoadSaved()
        {
            var s = new SynthesizeInputs();
            s.VoicesFolder = EditorPrefs.GetString(TtsVoiceCatalog.VoicesFolderPrefKey, TtsVoiceCatalog.DefaultVoicesFolder);
            s.VoiceLabel = EditorPrefs.GetString(PrefSelectedVoice, TtsVoiceCatalog.BuiltInLabel);
            s.CustomVoicePath = EditorPrefs.GetString(PrefCustomVoicePath, "");
            s.Seed = EditorPrefs.GetInt(PrefSeed, DefaultSeed);
            s.LanguageAuto = EditorPrefs.GetBool(PrefLanguageAuto, true);
            s.LanguageCode = EditorPrefs.GetString(PrefLanguageCode, "");
            s.AudioExportFolder = EditorPrefs.GetString(PrefAudioFolder, TtsAudioGenerator.DefaultAudioFolder);
            s.Batch = Mathf.Clamp(EditorPrefs.GetInt(PrefInputMode, 0), 0, 1) == 1;
            s.SingleSource = Mathf.Clamp(EditorPrefs.GetInt(PrefSingleSource, SourcePlainText), 0, SourceCsv);
            s.SingleName = EditorPrefs.GetString(PrefSingleName, "");
            s.SingleTxt = EditorPrefs.GetString(PrefSingleTxt, "");
            s.SingleCsv = EditorPrefs.GetString(PrefSingleCsv, "");
            s.SingleClipId = EditorPrefs.GetString(PrefSingleClipId, "");
            s.BatchFromCsv = Mathf.Clamp(EditorPrefs.GetInt(PrefBatchSource, 0), 0, 1) == 1;
            s.BatchTextFolder = EditorPrefs.GetString(PrefBatchTextFolder, "");
            s.IncludeSubfolders = EditorPrefs.GetBool(PrefIncludeSubfolders, false);
            s.KeepSubfolders = EditorPrefs.GetBool(PrefKeepSubfolders, true);
            s.BatchCsv = EditorPrefs.GetString(PrefBatchCsv, "");
            s.OutputBeside = EditorPrefs.GetBool(PrefOutputBeside, true);
            s.Overwrite = (OverwritePolicy)Mathf.Clamp(EditorPrefs.GetInt(PrefOverwrite, (int)OverwritePolicy.Ask), 0, 2);
            s.OverwriteSingle = LoadSingleOverwrite(PrefOverwriteSingle, s.Overwrite);
            s.Provider = RecognizeInputs.SavedProvider();
            s.CoachMode = TtsLanguageCoachSettings.Mode;
            s.CoachLevel = TtsLanguageCoachSettings.Level;
            return s;
        }








        public static OverwritePolicy LoadSingleOverwrite(string singleKey, OverwritePolicy batchValue)
        {
            if (!EditorPrefs.HasKey(singleKey)) EditorPrefs.SetInt(singleKey, (int)batchValue);
            return (OverwritePolicy)Mathf.Clamp(EditorPrefs.GetInt(singleKey, (int)batchValue),
                0, (int)OverwritePolicy.KeepAndIterate);
        }
    }
}
#endif
