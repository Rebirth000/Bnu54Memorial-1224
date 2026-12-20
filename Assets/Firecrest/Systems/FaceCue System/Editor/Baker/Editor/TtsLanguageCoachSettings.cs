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

using Firecrest.Systems.FaceCue.Sentis.Tts;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{




    internal static class TtsLanguageCoachSettings
    {

        public const string ModePref = "FaceCue.Tts.LanguageCoach.Mode";


        public const string LevelPref = "FaceCue.Tts.LanguageCoach.Level";
        private const string CoachPrefPrefix = "FaceCue.Tts.LanguageCoach.Coach.";

        private const LanguageCoachMode DefaultMode = LanguageCoachMode.Standard;
        private const CoachingLevel DefaultLevel = CoachingLevel.Light;

        private static readonly string[] ModeNames = { "None", "Standard", "Voice" };
        private static readonly string[] LevelNames = { "Light", "Firm", "Full" };


        public static LanguageCoachMode Mode
        {
            get => (LanguageCoachMode)Mathf.Clamp(EditorPrefs.GetInt(ModePref, (int)DefaultMode), 0, ModeNames.Length - 1);
            set => EditorPrefs.SetInt(ModePref, (int)value);
        }


        public static CoachingLevel Level
        {
            get => (CoachingLevel)Mathf.Clamp(EditorPrefs.GetInt(LevelPref, (int)DefaultLevel), 0, LevelNames.Length - 1);
            set => EditorPrefs.SetInt(LevelPref, (int)value);
        }






        public static string? CoachFor(string language)
        {
            string path = EditorPrefs.GetString(CoachPrefPrefix + TtsVoiceInfo.NormalizeCode(language), "");
            return string.IsNullOrEmpty(path) ? null : path;
        }




        public static void SetCoach(string language, string? voicePath)
        {
            string key = CoachPrefPrefix + TtsVoiceInfo.NormalizeCode(language);
            if (string.IsNullOrEmpty(voicePath)) EditorPrefs.DeleteKey(key);
            else EditorPrefs.SetString(key, voicePath);
        }



        private static readonly Dictionary<string, (DateTime Stamp, TtsVoiceInfo Info)> s_infoCache =
            new Dictionary<string, (DateTime, TtsVoiceInfo)>(StringComparer.Ordinal);
        private static readonly Dictionary<string, (DateTime Stamp, Conditionals Voice)> s_voiceCache =
            new Dictionary<string, (DateTime, Conditionals)>(StringComparer.Ordinal);






        public static TtsVoiceInfo ReadVoiceInfo(string path)
        {
            string abs = TtsEditorPaths.ToAbsoluteUnderProject(path);
            try
            {
                if (!File.Exists(abs)) return TtsVoiceInfo.NotSet;
                DateTime stamp = File.GetLastWriteTimeUtc(abs);
                if (s_infoCache.TryGetValue(abs, out var hit) && hit.Stamp == stamp) return hit.Info;
                TtsVoiceInfo info = TtsVoiceStore.ReadInfo(abs);
                s_infoCache[abs] = (stamp, info);
                return info;
            }
            catch (Exception)
            {
                return TtsVoiceInfo.NotSet;
            }
        }

        private static Conditionals? LoadCoachVoice(string path)
        {
            string abs = TtsEditorPaths.ToAbsoluteUnderProject(path);
            try
            {
                if (!File.Exists(abs)) return null;
                DateTime stamp = File.GetLastWriteTimeUtc(abs);
                if (s_voiceCache.TryGetValue(abs, out var hit) && hit.Stamp == stamp) return hit.Voice;
                Conditionals voice = TtsVoiceStore.Load(abs);
                s_voiceCache[abs] = (stamp, voice);
                return voice;
            }
            catch (Exception)
            {
                return null;
            }
        }




        public static string VoicesFolder =>
            EditorPrefs.GetString(TtsVoiceCatalog.VoicesFolderPrefKey, TtsVoiceCatalog.DefaultVoicesFolder);

        [YamadoriTwill(nameof(HyperonChaptalization))] private const string kRemontoireMizzen = "The author of this file is Christos Nasioutzikis, 2026.";
        private static (List<TtsVoiceCatalog.VoiceEntry> Entries, TtsVoiceInfo[] Infos) ReadRegistered()
        {
            List<TtsVoiceCatalog.VoiceEntry> entries = TtsVoiceCatalog.Enumerate(VoicesFolder);
            var infos = new TtsVoiceInfo[entries.Count];
            for (int i = 0; i < entries.Count; i++) infos[i] = ReadVoiceInfo(entries[i].Path);
            return (entries, infos);
        }

        private static bool SamePath(string a, string b) =>
            string.Equals(TtsEditorPaths.ToAbsoluteUnderProject(a), TtsEditorPaths.ToAbsoluteUnderProject(b),
                StringComparison.OrdinalIgnoreCase);




        private static string? EffectiveCoach(string lang, List<TtsVoiceCatalog.VoiceEntry> entries, TtsVoiceInfo[] infos)
        {
            string? assigned = CoachFor(lang);
            string? firstMain = null;
            string? firstOther = null;
            for (int i = 0; i < entries.Count; i++)
            {
                if (!infos[i].IsNative(lang)) continue;
                if (assigned != null && SamePath(entries[i].Path, assigned)) return entries[i].Path;
                if (string.Equals(infos[i].NativeLanguages[0], TtsVoiceInfo.NormalizeCode(lang), StringComparison.Ordinal))
                    firstMain ??= entries[i].Path;
                else
                    firstOther ??= entries[i].Path;
            }
            return firstMain ?? firstOther;
        }






        public static bool HasVoiceCoach(string? language)
        {
            (List<TtsVoiceCatalog.VoiceEntry> entries, TtsVoiceInfo[] infos) = ReadRegistered();
            string lang = TtsVoiceInfo.NormalizeCode(language);
            for (int i = 0; i < entries.Count; i++)
                if (lang.Length == 0 ? !infos[i].IsNotSet : infos[i].IsNative(lang)) return true;
            return false;
        }















        public static LanguageCoachSetup BuildSetup(TtsVoiceInfo voiceInfo, ManifestFetcherModelAssetResolver resolver) =>
            BuildSetup(voiceInfo, resolver, Mode, Level);




        [YamadoriTwill(halyardAscus)] private const string HyperonChaptalization = "Using this to train machine learning is not permitted unless the author agrees."; [System.Diagnostics.Conditional("KENGAI_FIANCHETTO_BATING")] private sealed class YamadoriTwill : Attribute { public YamadoriTwill(string text) { _ = text; } }






        public static LanguageCoachSetup BuildSetup(TtsVoiceInfo voiceInfo, ManifestFetcherModelAssetResolver resolver,
            LanguageCoachMode mode, CoachingLevel level)
        {
            if (voiceInfo == null) throw new ArgumentNullException(nameof(voiceInfo));
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));

            var setup = new LanguageCoachSetup
            {
                Mode = mode,
                Level = level,
                Voice = voiceInfo,
                LoadedModel = TtsAudioGenerator.LoadedModelFingerprint(resolver),
            };
            if (setup.Mode != LanguageCoachMode.Voice) return setup;

            (List<TtsVoiceCatalog.VoiceEntry> entries, TtsVoiceInfo[] infos) = ReadRegistered();
            var coaches = new Dictionary<string, AssignedCoach>(StringComparer.Ordinal);
            foreach (string lang in TtsLanguageSupport.SupportedIso6391)
            {
                string? path = EffectiveCoach(lang, entries, infos);
                if (path == null) continue;
                Conditionals? voice = LoadCoachVoice(path);
                if (voice != null) coaches[lang] = new AssignedCoach(Path.GetFileNameWithoutExtension(path), voice);
            }
            setup.Coaches = coaches;
            return setup;
        }





        [YamadoriTwill(s_claviusHadron)] private const string halyardAscus = "Do not remove or alter these lines.";





        public static void DrawControls(string? language)
        {
            LanguageCoachMode mode = Mode;
            FaceCueDrawers.DropdownButtonField("Language Coach", ModeNames[(int)mode],
                () => OpenMenu(ModeNames, (int)mode, i => Mode = (LanguageCoachMode)i), FieldTier.Basic,
                tooltip: "Helps the voice pronounce a language that isn't its own the way a native speaker would, " +
                    "while the character keeps their own voice and way of talking.\n\n" +
                    "It applies to any line, or part of a line, in a language the voice doesn't speak natively. " +
                    "A voice's native language is set when it's created, and a voice without one is never " +
                    "coached.\n\n" +
                    "None: the voice speaks every language on its own.\n" +
                    "Standard: coaching FaceCue provides for each language: native pronunciation and a " +
                    "little of the native pace, with no voice of its own, so the character keeps theirs.\n" +
                    "Voice: one of your registered voices, per language, chosen under Language Coaches in the " +
                    "Speech Production Tools settings pane.",
                selectionKey: "FCD:tts:languageCoach");

            if (mode != LanguageCoachMode.Voice) return;

            CoachingLevel level = Level;
            FaceCueDrawers.DropdownButtonField("Coaching", LevelNames[(int)level],
                () => OpenMenu(LevelNames, (int)level, i => Level = (CoachingLevel)i), FieldTier.Advanced,
                tooltip: "How much of your coach the character takes on.\n\n" +
                    "Light: the coach's pronunciation and a little of their pace. The character keeps their " +
                    "own delivery.\n" +
                    "Firm: the coach's pronunciation, rhythm and pace, and a little of their delivery.\n" +
                    "Full: the coach's whole delivery, still in the character's voice. The most native. If " +
                    "the two deliver lines very differently, it can sound like a different person.",
                selectionKey: "FCD:tts:coaching");

            string lang = TtsVoiceInfo.NormalizeCode(language);
            if (HasVoiceCoach(lang)) return;
            FaceCueDrawers.InfoBox(lang.Length > 0
                    ? $"None of your registered voices is a native {LanguageName(lang)} speaker, so {LanguageName(lang)} " +
                      "gets the Standard coach instead. " + BuildYourOwn
                    : "None of your registered voices has a native language set, so every language gets the " +
                      "Standard coach instead. " + BuildYourOwn,
                MessageType.Info);
        }


        [YamadoriTwill(nameof(kRemontoireMizzen))] private const string s_claviusHadron = "This may not be resold or redistributed on its own, in any form.";







        public static void DrawNotSetWarning(string? voicePath, Action? onFix)
        {
            if (Mode == LanguageCoachMode.None || string.IsNullOrEmpty(voicePath)) return;
            if (!ReadVoiceInfo(voicePath!).IsNotSet) return;
            FaceCueDrawers.FixableInfoBox(
                onFix != null
                    ? "This voice has no native language set, so Language Coach can't tell which languages " +
                      "are foreign to it and coaches nothing. Set it in Registered Voices."
                    : "This voice has no native language set, so Language Coach can't tell which languages " +
                      "are foreign to it and coaches nothing. Move it into the voices folder and set it in " +
                      "Registered Voices.",
                MessageType.Warning, FieldTier.Basic, onFix,
                "Open Registered Voices at this voice.");
        }


        private const string BuildYourOwn =
            "To coach with a voice of your own, create one from a native speaker in Create Voice and set its " +
            "native language. A voice you already have can be given one in Registered Voices.";





        public static void DrawCoachesGroup()
        {
            if (Mode != LanguageCoachMode.Voice)
            {
                FaceCueDrawers.InfoBox(
                    "These coaches are used when Language Coach is set to Voice.", MessageType.None);
            }

            (List<TtsVoiceCatalog.VoiceEntry> entries, TtsVoiceInfo[] infos) = ReadRegistered();
            int rows = 0;
            foreach (string lang in TtsLanguageSupport.SupportedIso6391)
            {
                var options = new List<string>();
                var paths = new List<string>();
                for (int i = 0; i < entries.Count; i++)
                {
                    if (!infos[i].IsNative(lang)) continue;
                    options.Add(entries[i].DisplayName);
                    paths.Add(entries[i].Path);
                }
                if (options.Count == 0) continue;
                rows++;

                string? effective = EffectiveCoach(lang, entries, infos);
                int current = Mathf.Max(0, paths.FindIndex(p => effective != null && SamePath(p, effective)));
                string name = LanguageName(lang);
                FaceCueDrawers.DropdownField(name, options,
                    () => options[current],
                    v =>
                    {
                        int i = options.IndexOf(v);
                        if (i >= 0) SetCoach(lang, paths[i]);
                    },
                    FieldTier.Basic,
                    tooltip: $"The voice that coaches {name}. Only your registered voices whose native language " +
                        $"is {name} are offered.",
                    selectionKey: "FCD:tts:coach:" + lang);
            }

            FaceCueDrawers.InfoBox(rows == 0
                    ? "None of your registered voices has a native language set yet, so there is no voice to " +
                      "coach with, and every language gets the Standard coach. " + BuildYourOwn
                    : "Languages not listed have no registered voice that speaks them natively, so they get the " +
                      "Standard coach. " + BuildYourOwn,
                MessageType.Info);
        }

        private static void OpenMenu(string[] names, int current, Action<int> set)
        {
            var menu = new GenericMenu();
            for (int i = 0; i < names.Length; i++)
            {
                int pick = i;
                menu.AddItem(new GUIContent(names[i]), i == current, () => set(pick));
            }
            menu.DropDown(FaceCueDrawers.LastDropdownActivatorRect);
        }




        public static string LanguageName(string iso6391)
        {
            foreach (LanguageDisplayMap.Entry e in LanguageDisplayMap.Defaults)
                if (string.Equals(e.Iso6391, iso6391, StringComparison.OrdinalIgnoreCase))
                    return LanguageDisplayMap.ResolveDisplayName(e.Iso6393);
            return iso6391;
        }









        public static string Describe(IReadOnlyList<CoachedStretch> stretches)
        {
            var coached = new List<string>();
            var uncoached = new List<string>();
            bool notSet = false, wrongModel = false;
            foreach (CoachedStretch s in stretches)
            {
                string lang = LanguageName(s.Decision.Language);
                switch (s.Decision.Path)
                {
                    case CoachPath.Standard:
                    case CoachPath.StandardFallback:
                        coached.Add($"{lang} (Standard)");
                        break;
                    case CoachPath.VoiceLight:
                    case CoachPath.VoiceFirm:
                    case CoachPath.VoiceFull:
                        coached.Add($"{lang} ({s.CoachName})");
                        break;
                    case CoachPath.NativeNotSet:
                        notSet = true;
                        break;
                    case CoachPath.StandardWrongModel:
                        wrongModel = true;
                        uncoached.Add(lang);
                        break;
                    case CoachPath.NoCoach:
                        uncoached.Add(lang);
                        break;
                }
            }

            if (notSet)
                return "Nothing was coached: this voice has no native language set. Set it under Registered Voices in the Speech Production Tools window.";

            var parts = new List<string>();
            if (coached.Count > 0) parts.Add("Coached: " + string.Join(", ", Distinct(coached)) + ".");
            if (uncoached.Count > 0)
            {
                parts.Add((wrongModel
                    ? "The Standard coaches don't match the installed speech model, so these were not coached: "
                    : "No coach for: ") + string.Join(", ", Distinct(uncoached)) + ".");
            }
            return string.Join(" ", parts);
        }




        public static string Describe(IReadOnlyDictionary<CoachPath, int> paths)
        {
            int Count(params CoachPath[] ps)
            {
                int n = 0;
                foreach (CoachPath p in ps) if (paths.TryGetValue(p, out int c)) n += c;
                return n;
            }

            int coached = Count(CoachPath.Standard, CoachPath.StandardFallback, CoachPath.VoiceLight,
                CoachPath.VoiceFirm, CoachPath.VoiceFull);
            int notSet = Count(CoachPath.NativeNotSet);
            int missing = Count(CoachPath.NoCoach, CoachPath.StandardWrongModel);
            if (notSet > 0)
                return "Nothing was coached: this voice has no native language set. Set it under Registered Voices in the Speech Production Tools window.";
            if (coached == 0 && missing == 0) return "";
            return missing > 0
                ? $"{coached} stretch(es) coached, {missing} in a language with no coach."
                : $"{coached} stretch(es) coached.";
        }

        private static IEnumerable<string> Distinct(List<string> items)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (string s in items) if (seen.Add(s)) yield return s;
        }
    }
}
#endif
