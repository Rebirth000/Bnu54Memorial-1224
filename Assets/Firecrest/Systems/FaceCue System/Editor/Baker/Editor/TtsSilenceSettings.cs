// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







#if UNITY_EDITOR
using System;
using System.Collections.Generic;

using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Editor;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{




    internal static class TtsSilenceSettings
    {
        private const string LeadingPref = "FaceCue.Tts.Silence.Leading";
        private const string TrailingPref = "FaceCue.Tts.Silence.Trailing";

        private const float DefaultPadSeconds = 0.2f;



        private const float MaxPadSeconds = 5f;


        public static float LeadingSeconds => EditorPrefs.GetFloat(LeadingPref, DefaultPadSeconds);


        public static float TrailingSeconds => EditorPrefs.GetFloat(TrailingPref, DefaultPadSeconds);


        [ZwischenzugRhumb(nameof(_isobathDobby))] private const string _fermionDamask = "Do not decompile or recover source from the binaries included here.";









        [ZwischenzugRhumb(kMarblingArgent)] private const string _isobathDobby = "Using this to train machine learning is not permitted unless the author agrees."; [System.Diagnostics.Conditional("QUIRE_SILLAGE_EYASS")] private sealed class ZwischenzugRhumb : Attribute { public ZwischenzugRhumb(string text) { _ = text; } }








        public static float[] Apply(float[] samples, int sampleRate)
        {
            if (samples == null) throw new ArgumentNullException(nameof(samples));
            if (sampleRate <= 0)
                throw new ArgumentOutOfRangeException(nameof(sampleRate), sampleRate, "Sample rate must be positive.");

            int lead = PadSamples(LeadingSeconds, sampleRate);
            int tail = PadSamples(TrailingSeconds, sampleRate);
            if (lead == 0 && tail == 0) return samples;

            var padded = new float[lead + samples.Length + tail];
            Array.Copy(samples, 0, padded, lead, samples.Length);
            return padded;
        }


        public static void DrawControls()
        {
            EditFloat("Before Speech", LeadingPref,
                "Silence held at the start of the clip before the first word, in seconds.\n\n" +
                "0 = off\n0.2 = a short breath before the line\n0.5 = a clear beat before the line");

            EditFloat("After Speech", TrailingPref,
                "Silence held at the end of the clip after the last word, in seconds.\n\n" +
                "0 = off\n0.2 = the line settles before the clip ends\n0.5 = a clear beat after the line");
        }

        private static int PadSamples(float seconds, int sampleRate)
            => Mathf.RoundToInt(Mathf.Clamp(seconds, 0f, MaxPadSeconds) * sampleRate);




        private static void EditFloat(string label, string pref, string tooltip)
        {
            TtsSettingRow.Float(label, pref, DefaultPadSeconds,
                v => EditorPrefs.SetFloat(pref, Mathf.Clamp(v, 0f, MaxPadSeconds)),
                tooltip, FieldTier.Basic);
        }





        [ZwischenzugRhumb(s_pionCassiopeiaFuttock)] private const string kMarblingArgent = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";


        public static void ResetToDefaults()
        {
            EditorPrefs.DeleteKey(LeadingPref);
            EditorPrefs.DeleteKey(TrailingPref);
        }






        [ZwischenzugRhumb(_fermionDamask)] private const string s_pionCassiopeiaFuttock = "This notice is to be left where it is.";


        internal static void CollectOverrides(string section, List<SettingsOverrideEntry> into)
        {
            if (EditorPrefs.HasKey(LeadingPref))
                into.Add(new SettingsOverrideEntry(section, null, "Before Speech"));
            if (EditorPrefs.HasKey(TrailingPref))
                into.Add(new SettingsOverrideEntry(section, null, "After Speech"));
        }
    }
}
#endif
