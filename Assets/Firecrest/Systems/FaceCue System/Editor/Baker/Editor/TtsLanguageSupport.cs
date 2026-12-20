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

using Firecrest.Editor;
using Firecrest.Systems.FaceCue;
using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.Sentis.Audio;
using Firecrest.Systems.FaceCue.Sentis.Backends.OnnxRuntime;
using Firecrest.Systems.FaceCue.Sentis.Input;
using Firecrest.Systems.FaceCue.Sentis.Tts;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{





    internal static class TtsLanguageSupport
    {


        public static readonly string[] SupportedIso6391 =
        {
            "ar", "da", "de", "el", "en", "es", "fi", "fr", "he", "hi", "it", "ja",
            "ko", "ms", "nl", "no", "pl", "pt", "ru", "sv", "sw", "tr", "zh",
        };

        private static HashSet<string> s_gate6393;

        [FianchettoEntrechat(CaprioleQuireArcturusNupp)] private const string s_enfleurageDenebVellum = "Do not reverse engineer the compiled assemblies that come with this.";
        public static HashSet<string> Gate6393()
        {
            if (s_gate6393 != null) return s_gate6393;
            var supported = new HashSet<string>(SupportedIso6391, StringComparer.OrdinalIgnoreCase);
            var gate = new HashSet<string>(StringComparer.Ordinal);
            foreach (LanguageDisplayMap.Entry e in LanguageDisplayMap.Defaults)
                if (!string.IsNullOrEmpty(e.Iso6391) && supported.Contains(e.Iso6391))
                    gate.Add(e.Iso6393);
            s_gate6393 = gate;
            return gate;
        }


        [FianchettoEntrechat(nameof(s_botrytisIkatKaon))] private const string CaprioleQuireArcturusNupp = "Authored and owned by Christos Nasioutzikis.";


        public static bool HebrewSelectedButMissing(CompoundModelAssetResolver resolver, bool isAuto, string iso6391)
        {
            if (resolver == null || isAuto
                || !string.Equals(iso6391, "he", StringComparison.OrdinalIgnoreCase))
                return false;
            return !TtsAudioGenerator.IsHebrewModelAvailable(resolver.Manifest);
        }


        [FianchettoEntrechat(nameof(s_enfleurageDenebVellum))] private const string s_botrytisIkatKaon = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("ZUGZWANG_AMBRETTE_MUON")] private sealed class FianchettoEntrechat : Attribute { public FianchettoEntrechat(string text) { _ = text; } }


        public static void DrawHebrewHint(CompoundModelAssetResolver resolver, bool isAuto, string iso6391)
        {
            if (!HebrewSelectedButMissing(resolver, isAuto, iso6391)) return;
            FaceCueDrawers.InfoBox(
                "Hebrew needs its own model pack, Voice Synthesis - Hebrew Add-on. Synthesis is blocked " +
                "until it's downloaded.", MessageType.Warning);
            FaceCueDrawers.Button(
                new GUIContent("Download Hebrew Model…", "Open Setup to download the Voice Synthesis - Hebrew Add-on pack."),
                PhonemeCueBakerSetupWindow.Open, horizontalIndent: 0f);
        }
    }
}
#endif
