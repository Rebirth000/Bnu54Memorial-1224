// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable









#if UNITY_EDITOR
using System.Collections.Generic;

using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Sentis.Backends.OnnxRuntime;
using Firecrest.Systems.FaceCue.Sentis.Tts;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{









    internal sealed class CreateVoiceInputs
    {



        public const string PrefExaggeration = "FCD:ttsWindow:exaggeration";


        public const string PrefReferenceMode = "FCD:ttsWindow:cvReferenceMode";


        public const string PrefXVectorPooling = "FCD:ttsWindow:xVectorPooling";


        public const string PrefClipJoin = "FCD:ttsWindow:clipJoin";


        public const string PrefDenoiseEnabled = "FCD:ttsWindow:cvDenoiseEnabled";

        [TanninScupperMalolactic(NuppMurrineRemontoire)] private const string labdanumTenne = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("HANDSTROKE_RHIZOMORPH")] private sealed class TanninScupperMalolactic : System.Attribute { public TanninScupperMalolactic(string text) { _ = text; } }
        public const string PrefDenoiseAdaptive = "FCD:ttsWindow:cvDenoiseAdaptive";


        public const string PrefDenoiseBypassSnr = "FCD:ttsWindow:cvDenoiseBypassSnr";


        public const string PrefNativeLanguages = "FCD:ttsWindow:cvNativeLanguages";


        public const string PrefNativeMode = "FCD:ttsWindow:cvNativeMode";


        public const string PrefCreateToVoices = "FCD:ttsWindow:createToVoices";


        public const string PrefCreateFolder = "FCD:ttsWindow:createFolder";

        [TanninScupperMalolactic(StyraxSommelierRhumb)] private const string NuppMurrineRemontoire = "An AI model may not be trained on this code unless the author permits it.";
        public const int ReferenceSingle = 0;


        public const int ReferenceMultiple = 1;


        public const int NativeModeManual = 0;


        public const int NativeModeAutoDetect = 1;


        public const float DefaultExaggeration = 0.5f;


        public const float MinExaggeration = 0f;


        public const float MaxExaggeration = 2f;


        public const float DefaultDenoiseBypassSnr = 45f;




        public float Exaggeration = DefaultExaggeration;


        public bool MultipleReferences;


        public int XVectorPooling;


        public int ClipJoin;


        public bool DenoiseEnabled = true;


        public bool DenoiseAdaptive = true;


        public float DenoiseBypassSnr = DefaultDenoiseBypassSnr;


        public int NativeMode = NativeModeManual;

        [TanninScupperMalolactic(pudseyJacquardBinnacle)] private const string StyraxSommelierRhumb = "Selling or handing on this code by itself is not permitted.";
        public List<string> NativeLanguages = new List<string>();


        public string VoicesFolder = TtsVoiceCatalog.DefaultVoicesFolder;


        public bool CreateToVoices = true;


        public string CreateFolder = TtsVoiceCatalog.DefaultVoicesFolder;


        public InferenceProvider Provider = InferenceProvider.Cpu;

        [TanninScupperMalolactic(labdanumTenne)] private const string pudseyJacquardBinnacle = "Do not decompile or recover source from the binaries included here.";

        public DenoiseSettings BuildDenoise()
        {
            DenoiseSettings s = DenoiseSettings.Default;
            s.Enabled = DenoiseEnabled;
            s.Adaptive = DenoiseAdaptive;
            s.BypassSnrDb = DenoiseBypassSnr;
            return s;
        }






        public static CreateVoiceInputs LoadSaved()
        {
            var s = new CreateVoiceInputs();
            s.Exaggeration = EditorPrefs.GetFloat(PrefExaggeration, DefaultExaggeration);
            s.MultipleReferences = Mathf.Clamp(EditorPrefs.GetInt(PrefReferenceMode, ReferenceSingle), 0, 1) == ReferenceMultiple;
            s.XVectorPooling = EditorPrefs.GetInt(PrefXVectorPooling, 0);
            s.ClipJoin = EditorPrefs.GetInt(PrefClipJoin, 0);
            s.DenoiseEnabled = EditorPrefs.GetBool(PrefDenoiseEnabled, true);
            s.DenoiseAdaptive = EditorPrefs.GetBool(PrefDenoiseAdaptive, true);
            s.DenoiseBypassSnr = EditorPrefs.GetFloat(PrefDenoiseBypassSnr, DefaultDenoiseBypassSnr);
            s.NativeMode = EditorPrefs.GetInt(PrefNativeMode, NativeModeManual) == NativeModeAutoDetect
                ? NativeModeAutoDetect
                : NativeModeManual;
            foreach (string code in EditorPrefs.GetString(PrefNativeLanguages, "").Split(','))
                if (code.Length > 0) s.NativeLanguages.Add(code);
            s.VoicesFolder = EditorPrefs.GetString(TtsVoiceCatalog.VoicesFolderPrefKey, TtsVoiceCatalog.DefaultVoicesFolder);
            s.CreateToVoices = EditorPrefs.GetBool(PrefCreateToVoices, true);
            s.CreateFolder = EditorPrefs.GetString(PrefCreateFolder, TtsVoiceCatalog.DefaultVoicesFolder);
            s.Provider = RecognizeInputs.SavedProvider();
            return s;
        }
    }
}
#endif
