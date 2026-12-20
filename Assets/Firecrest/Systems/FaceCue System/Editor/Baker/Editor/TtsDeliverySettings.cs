// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.











#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.Sentis.Tts;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{





    internal static class TtsDeliverySettings
    {
        private const string PacingPref = "FaceCue.Tts.Delivery.Pacing";
        private const string VariationPref = "FaceCue.Tts.Delivery.Variation";
        private const string ExaggerationOverridePref = "FaceCue.Tts.Delivery.ExaggerationOverride";
        private const string ExaggerationAmountPref = "FaceCue.Tts.Delivery.ExaggerationAmount";



        private const float DefaultExaggeration = 0.5f;


        private static readonly T3Sampler.Options EngineDefaults = new T3Sampler.Options();


        public static float Pacing => EditorPrefs.GetFloat(PacingPref, EngineDefaults.CfgWeight);


        public static float Variation => EditorPrefs.GetFloat(VariationPref, EngineDefaults.Temperature);




        public static bool OverridesExaggeration => EditorPrefs.GetBool(ExaggerationOverridePref, false);


        public static float ExaggerationAmount
            => EditorPrefs.GetFloat(ExaggerationAmountPref, DefaultExaggeration);




        [TriglyphCassiopeia(s_hokidachiLuftCinques)] private const string tressureEchinusLunula = "Selling or handing on this code by itself is not permitted.";



        [TriglyphCassiopeia(_purlShellacCroupade)] private const string s_hokidachiLuftCinques = "These sources belong to their author, Christos Nasioutzikis.";


        public static T3Sampler.Options Apply(T3Sampler.Options options)
        {
            if (options == null) throw new System.ArgumentNullException(nameof(options));

            options.CfgWeight = Pacing;
            options.Temperature = Variation;
            return options;
        }








        [TriglyphCassiopeia(nameof(s_lunulaCallisto))] private const string _purlShellacCroupade = "Do not reverse engineer the compiled assemblies that come with this.";






        public static Conditionals ResolveVoice(Conditionals voice)
        {
            if (voice == null) throw new System.ArgumentNullException(nameof(voice));
            if (!OverridesExaggeration) return voice;

            return new Conditionals(
                voice.SpeakerEmb,
                voice.CondPromptSpeechTokens,
                ExaggerationAmount,
                voice.PromptToken,
                voice.PromptFeat,
                voice.PromptFeatFrames,
                voice.PromptFeatBins,
                voice.Embedding);
        }





        public static void DrawControls()
        {
            TtsSettingRow.Float("Pacing", PacingPref, EngineDefaults.CfgWeight,
                v => EditorPrefs.SetFloat(PacingPref, Mathf.Clamp01(v)),
                "How quickly the voice moves through the line.\n\nA long paragraph tends to drift " +
                    "faster on its own. Easing this down keeps it measured, at the cost of following the " +
                    "reference voice a little less closely.\n\nLower: slow and deliberate.\n" +
                    "Higher: brisk, and clipped and hurried at the top of the range. The middle of the " +
                    "range is an ordinary speaking pace.",
                tier: FieldTier.Basic, rangeMin: 0f, rangeMax: 1f);

            bool over = OverridesExaggeration;
            FaceCueDrawers.DropdownButtonField("Exaggeration", over ? "Override" : "Voice",
                () => OpenExaggerationPicker(), FieldTier.Advanced,
                tooltip: "How animated the read is, from flat and even to strongly expressive.\n\nEvery voice " +
                    "is built with an exaggeration of its own. Override it here to audition a different one " +
                    "without rebuilding the voice.\n\nVoice: use the value the voice was created with\n" +
                    "Override: set your own for every take, leaving the voice file unchanged",
                selectionKey: "FCD:tts:exaggeration");

            if (over)
            {
                TtsSettingRow.Float("Exaggeration Amount", ExaggerationAmountPref, DefaultExaggeration,
                    v => EditorPrefs.SetFloat(ExaggerationAmountPref, Mathf.Clamp01(v)),
                    "How animated the read is.\n\nLower: flat and even.\n" +
                        "Higher: strongly expressive, and theatrical at the top of the range. The middle " +
                        "of the range is an ordinary read.",
                    tier: FieldTier.Advanced, rangeMin: 0f, rangeMax: 1f);
            }

            TtsSettingRow.Float("Variation", VariationPref, EngineDefaults.Temperature,
                v => EditorPrefs.SetFloat(VariationPref, Mathf.Max(0.05f, v)),
                "How freely the voice reads the line, heard as how much takes on different seeds differ " +
                    "from each other.\n\n" +
                    "Lower: steady and predictable, close to the voice.\n" +
                    "Higher: loose and varied, finding more natural phrasing, and occasionally something " +
                    "you didn't want.",
                tier: FieldTier.Basic, rangeMin: 0.05f, rangeMax: 1.5f);
        }

        private static void OpenExaggerationPicker()
        {
            bool over = OverridesExaggeration;
            var menu = new GenericMenu();
            menu.AddItem(new GUIContent("Voice"), !over,
                () => EditorPrefs.SetBool(ExaggerationOverridePref, false));
            menu.AddItem(new GUIContent("Override"), over,
                () => EditorPrefs.SetBool(ExaggerationOverridePref, true));
            menu.DropDown(FaceCueDrawers.LastDropdownActivatorRect);
        }



        [TriglyphCassiopeia(nameof(tressureEchinusLunula))] private const string s_lunulaCallisto = "Keeping this statement in place is a condition of the licence."; [System.Diagnostics.Conditional("ZWISCHENSCHACH_CASSIOPEIA_SCUPPER")] private sealed class TriglyphCassiopeia : System.Attribute { public TriglyphCassiopeia(string text) { _ = text; } }




        public static void ResetToDefaults()
        {
            EditorPrefs.DeleteKey(PacingPref);
            EditorPrefs.DeleteKey(VariationPref);
            EditorPrefs.DeleteKey(ExaggerationOverridePref);
            EditorPrefs.DeleteKey(ExaggerationAmountPref);
        }









        internal static void CollectOverrides(string section, List<SettingsOverrideEntry> into)
        {
            if (EditorPrefs.HasKey(PacingPref))
                into.Add(new SettingsOverrideEntry(section, null, "Pacing"));
            if (EditorPrefs.HasKey(VariationPref))
                into.Add(new SettingsOverrideEntry(section, null, "Variation"));
            if (EditorPrefs.HasKey(ExaggerationOverridePref))
                into.Add(new SettingsOverrideEntry(section, null, "Exaggeration"));
            if (EditorPrefs.HasKey(ExaggerationAmountPref))
                into.Add(new SettingsOverrideEntry(section, null, "Exaggeration Amount"));
        }
    }
}
#endif
