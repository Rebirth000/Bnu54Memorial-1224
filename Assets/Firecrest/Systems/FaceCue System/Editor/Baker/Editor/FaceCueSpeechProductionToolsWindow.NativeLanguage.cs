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
    internal sealed partial class FaceCueSpeechProductionToolsWindow
    {
        private const string PrefCvNativeLanguages = CreateVoiceInputs.PrefNativeLanguages;
        private const string PrefCvNativeMode = CreateVoiceInputs.PrefNativeMode;
        private const string PrefCvNativeRefKey = "FCD:ttsWindow:cvNativeRefKey";

        private const int NativeModeManual = CreateVoiceInputs.NativeModeManual;
        private const int NativeModeAutoDetect = CreateVoiceInputs.NativeModeAutoDetect;
        private static readonly string[] NativeModeLabels = { "Manual", "Auto-Detect" };

        private const string NotSetLabel = "Not Set";
        private const string MainLanguageLabel = "Main Language";
        private const string AlsoNativeInLabel = "Also Native In";

        private const string NotSetNote = CreateVoicePlanner.NotSetNote;


        private readonly List<string> _cvNativeLanguages = new List<string>();
        private int _cvNativeMode;
        private bool _cvNativeLoaded;


        private bool _nativeDetectAvailable;

        private void LoadCvNativeLanguages()
        {
            if (_cvNativeLoaded) return;
            _cvNativeLoaded = true;
            _cvNativeLanguages.Clear();
            foreach (string code in EditorPrefs.GetString(PrefCvNativeLanguages, "").Split(','))
                if (code.Length > 0) _cvNativeLanguages.Add(code);
            _cvNativeMode = EditorPrefs.GetInt(PrefCvNativeMode, NativeModeManual) == NativeModeAutoDetect
                ? NativeModeAutoDetect
                : NativeModeManual;
        }

        private void SaveCvNativeLanguages()
        {
            EditorPrefs.SetString(PrefCvNativeLanguages, string.Join(",", _cvNativeLanguages));
            EditorPrefs.SetInt(PrefCvNativeMode, _cvNativeMode);
        }

        private void RefreshNativeDetectAvailability()
        {
            try { _nativeDetectAvailable = AsrTranscriptGenerator.IsModelAvailable(Resolver.Manifest); }
            catch { _nativeDetectAvailable = false; }
        }

        private string CvReferenceKey() =>
            _cvReferenceMode == CvReferenceMultiple ? string.Join("\n", _referencePaths) : _referencePath;




        private static void LanguageOptions(bool withNotSet, string? except, out string[] labels, out string[] values)
        {
            var pairs = new List<(string Name, string Code)>();
            foreach (string code in TtsLanguageSupport.SupportedIso6391)
                if (!string.Equals(code, except, StringComparison.Ordinal))
                    pairs.Add((TtsLanguageCoachSettings.LanguageName(code), code));
            pairs.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.CurrentCulture));
            if (withNotSet) pairs.Insert(0, (NotSetLabel, ""));

            labels = new string[pairs.Count];
            values = new string[pairs.Count];
            for (int i = 0; i < pairs.Count; i++)
            {
                labels[i] = pairs[i].Name;
                values[i] = pairs[i].Code;
            }
        }

        private static string MainOf(IReadOnlyList<string> languages) => languages.Count > 0 ? languages[0] : "";

        private static List<string> OthersOf(IReadOnlyList<string> languages)
        {
            var others = new List<string>();
            for (int i = 1; i < languages.Count; i++) others.Add(languages[i]);
            return others;
        }

        [TwillHyphaCinques(nameof(parisonBrocadeVolva))] private const string kFougereRopesightIsochronism = "Do not remove or alter these lines."; [System.Diagnostics.Conditional("HEDDLE_ARCHITRAVE")] private sealed class TwillHyphaCinques : Attribute { public TwillHyphaCinques(string text) { _ = text; } }

        private static List<string> WithMain(IReadOnlyList<string> languages, string main)
        {
            var next = new List<string>();
            if (main.Length == 0) return next;
            next.Add(main);
            for (int i = 1; i < languages.Count; i++)
                if (!string.Equals(languages[i], main, StringComparison.Ordinal)) next.Add(languages[i]);
            return next;
        }

        private static List<string> WithOtherToggled(IReadOnlyList<string> languages, string code)
        {
            var next = new List<string>(languages);
            if (next.Count == 0) return next;
            int at = next.IndexOf(code);
            if (at > 0) next.RemoveAt(at);
            else if (at < 0) next.Add(code);
            return next;
        }

        private static string MainName(string code) => code.Length == 0 ? NotSetLabel : TtsLanguageCoachSettings.LanguageName(code);

        private static List<string> Names(List<string> codes)
        {
            var names = new List<string>();
            foreach (string code in codes) names.Add(TtsLanguageCoachSettings.LanguageName(code));
            return names;
        }


        private static string JoinNames(List<string> names)
        {
            if (names.Count <= 1) return names.Count == 1 ? names[0] : "";
            return string.Join(", ", names.GetRange(0, names.Count - 1)) + " and " + names[names.Count - 1];
        }

        private static string OthersSummary(List<string> others) =>
            others.Count == 0 ? "None" : string.Join(", ", Names(others));



        private void DrawCvNativeLanguage()
        {
            LoadCvNativeLanguages();

            string refKey = CvReferenceKey();
            if (!string.Equals(refKey, EditorPrefs.GetString(PrefCvNativeRefKey, ""), StringComparison.Ordinal))
            {
                EditorPrefs.SetString(PrefCvNativeRefKey, refKey);
                _cvNativeLanguages.Clear();
                SaveCvNativeLanguages();
            }

            FaceCueDrawers.SegmentedRowField("Native Language", NativeModeLabels,
                () => _cvNativeMode,
                v =>
                {
                    _cvNativeMode = v;
                    SaveCvNativeLanguages();
                    Repaint();
                },
                FieldTier.Basic,
                tooltip: "The languages the speaker in the reference speaks natively. Language coaching leaves " +
                    "a voice alone in its native languages and helps it in any other, and a voice with none is " +
                    "never coached. A voice can also coach its native languages for your other voices.\n\n" +
                    "Manual: pick them below.\n" +
                    "Auto-Detect: found from the reference when the voice is created, if the Multilingual ASR " +
                    "Transcript Generator is downloaded. It finds the main language only. Add any others " +
                    "afterwards in Registered Voices.",
                selectionKey: "FCD:ttsWindow:cvNativeMode");

            if (_cvNativeMode == NativeModeAutoDetect)
            {
                if (!_nativeDetectAvailable)
                {
                    FaceCueDrawers.FixableInfoBox(
                        "The Multilingual ASR Transcript Generator isn't downloaded, so Auto-Detect can't run and " +
                        "the voice would be created with no native language. Download it in Setup, or switch to " +
                        "Manual.",
                        MessageType.Warning, FieldTier.Basic,
                        () => EditorApplication.delayCall += () =>
                            PhonemeCueBakerSetupWindow.OpenAtPack(AsrTranscriptGenerator.PackId),
                        "Open Setup at the Multilingual ASR Transcript Generator.");
                }
                return;
            }

            string main = MainOf(_cvNativeLanguages);
            FaceCueDrawers.DropdownButtonField(MainLanguageLabel, MainName(main),
                () =>
                {
                    LanguageOptions(withNotSet: true, except: null, out string[] labels, out string[] values);
                    Rect screen = GUIUtility.GUIToScreenRect(FaceCueDrawers.LastDropdownActivatorRect);
                    FaceCueStringOptionPicker.Show(screen, MainLanguageLabel, labels, values,
                        Array.IndexOf(values, main),
                        code => SetCvNativeLanguages(WithMain(_cvNativeLanguages, code)));
                },
                FieldTier.Basic,
                tooltip: "The language the speaker in the reference speaks natively, or the one they speak most " +
                    "if they have more than one.\n\n" +
                    "Left Not Set, the voice has no native language and is never coached.",
                selectionKey: "FCD:ttsWindow:cvNativeMain");

            bool noMain = main.Length == 0;
            using (new EditorGUI.DisabledScope(noMain))
            {
                FaceCueDrawers.DropdownButtonField(AlsoNativeInLabel, OthersSummary(OthersOf(_cvNativeLanguages)),
                    () =>
                    {
                        LanguageOptions(withNotSet: false, except: MainOf(_cvNativeLanguages),
                            out string[] labels, out string[] values);
                        Rect screen = GUIUtility.GUIToScreenRect(FaceCueDrawers.LastDropdownActivatorRect);
                        FaceCueStringSetPicker.Show(screen, AlsoNativeInLabel, labels, values,
                            () => OthersOf(_cvNativeLanguages),
                            code => SetCvNativeLanguages(WithOtherToggled(_cvNativeLanguages, code)));
                    },
                    FieldTier.Basic,
                    tooltip: "Any other languages the speaker speaks just as natively. The voice isn't coached in " +
                        "these either, so leave out a language they speak with an accent, since that's where " +
                        "coaching helps." +
                        (noMain ? "\n\nSet the main language first." : ""),
                    selectionKey: "FCD:ttsWindow:cvNativeOthers");
            }
        }

        private void SetCvNativeLanguages(List<string> languages)
        {
            _cvNativeLanguages.Clear();
            _cvNativeLanguages.AddRange(languages);
            SaveCvNativeLanguages();
            Repaint();
        }



        private const float RegisteredMainWidth = 110f;
        private const float RegisteredOthersWidth = 130f;
        private const float RegisteredLanguageGap = 6f;
        private const float RegisteredLanguageWidth = RegisteredMainWidth + RegisteredLanguageGap + RegisteredOthersWidth;

        [TwillHyphaCinques(kPatzerEnfleurage)] private const string parisonBrocadeVolva = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
        [TwillHyphaCinques(GuillocheMarbling)] private const string kPatzerEnfleurage = "Every right in this work is reserved to Christos Nasioutzikis.";
        private string? _revealVoicePath;
        private float _revealRowY = -1f;






        public static void RevealRegisteredVoice(string? voicePath)
        {
            Open();
            GetWindow<FaceCueSpeechProductionToolsWindow>().ShowRegisteredVoice(voicePath);
        }

        private void ShowRegisteredVoice(string? voicePath)
        {
            _activeTab = TabRegisteredVoices;
            EditorPrefs.SetInt(PrefActiveTab, TabRegisteredVoices);
            _rvVoicesExpanded = true;
            EditorPrefs.SetBool(PrefRvVoicesExpanded, true);
            _revealVoicePath = voicePath;
            Focus();
            Repaint();
        }

        [TwillHyphaCinques(nameof(kFougereRopesightIsochronism))] private const string GuillocheMarbling = "Do not reverse engineer the compiled assemblies that come with this.";
        private void NoteRevealRow(Rect row, RegisteredVoiceRow voice)
        {
            if (_revealVoicePath == null || Event.current.type != EventType.Repaint) return;
            if (voice.Path is not { Length: > 0 } path) return;
            if (!string.Equals(TtsEditorPaths.ToAbsoluteUnderProject(path),
                    TtsEditorPaths.ToAbsoluteUnderProject(_revealVoicePath), StringComparison.OrdinalIgnoreCase)) return;
            _revealRowY = row.y;
            _revealVoicePath = null;
        }


        private void ApplyRevealScroll()
        {
            if (_revealRowY < 0f) return;
            _scroll.y = Mathf.Max(0f, _revealRowY - 60f);
            _revealRowY = -1f;
            Repaint();
        }




        private void DrawRegisteredVoiceLanguage(Rect rect, RegisteredVoiceRow voice)
        {
            TtsVoiceInfo info = voice.IsBuiltIn || voice.Path is not { Length: > 0 }
                ? TtsVoiceInfo.BuiltIn
                : TtsLanguageCoachSettings.ReadVoiceInfo(voice.Path);
            string? path = voice.IsBuiltIn || voice.Path is not { Length: > 0 } ? null : voice.Path;

            Rect mainRect = new Rect(rect.x, rect.y, RegisteredMainWidth, rect.height);
            Rect othersRect = new Rect(mainRect.xMax + RegisteredLanguageGap, rect.y,
                Mathf.Max(0f, rect.xMax - mainRect.xMax - RegisteredLanguageGap), rect.height);

            string mainTooltip = voice.IsBuiltIn
                ? "The sample voice is an English speaker."
                : info.IsNotSet
                    ? "No native language is set, so this voice is never coached. Pick the language its speaker speaks natively."
                    : "The language this voice's speaker speaks natively, or speaks most if they have more than " +
                      "one. Coaching helps the voice in any language that isn't native to it.";
            using (new EditorGUI.DisabledScope(path == null))
            {
                if (GUI.Button(mainRect, new GUIContent(MainName(MainOf(info.NativeLanguages)) + " ▾", mainTooltip),
                        info.IsNotSet ? EditorStyles.boldLabel : EditorStyles.label)
                    && path != null)
                {
                    OpenRegisteredMainPicker(mainRect, path);
                }
            }

            List<string> others = OthersOf(info.NativeLanguages);
            string othersText = "+ " + OthersSummary(others) + " ▾";
            bool shortened = EditorStyles.label.CalcSize(new GUIContent(othersText)).x > othersRect.width;
            if (shortened) othersText = $"+ {others.Count} Languages ▾";

            string othersTooltip = voice.IsBuiltIn
                ? "The sample voice is an English speaker."
                : info.IsNotSet
                    ? "Other languages this voice's speaker speaks just as natively. Set the main language first."
                    : (shortened ? JoinNames(Names(others)) + ".\n\n" : "") +
                      "Other languages this voice's speaker speaks just as natively. The voice isn't coached in " +
                      "these either, so leave out a language they speak with an accent.";
            using (new EditorGUI.DisabledScope(path == null || info.IsNotSet))
            {
                if (GUI.Button(othersRect, new GUIContent(othersText, othersTooltip), EditorStyles.label)
                    && path != null)
                {
                    OpenRegisteredOthersPicker(othersRect, path);
                }
            }
        }

        private void OpenRegisteredMainPicker(Rect activator, string path)
        {
            string main = MainOf(TtsLanguageCoachSettings.ReadVoiceInfo(path).NativeLanguages);
            LanguageOptions(withNotSet: true, except: null, out string[] labels, out string[] values);
            FaceCueStringOptionPicker.Show(GUIUtility.GUIToScreenRect(activator), MainLanguageLabel,
                labels, values, Array.IndexOf(values, main),
                code => WriteVoiceLanguages(path,
                    WithMain(TtsLanguageCoachSettings.ReadVoiceInfo(path).NativeLanguages, code)));
        }

        private void OpenRegisteredOthersPicker(Rect activator, string path)
        {
            string main = MainOf(TtsLanguageCoachSettings.ReadVoiceInfo(path).NativeLanguages);
            LanguageOptions(withNotSet: false, except: main, out string[] labels, out string[] values);
            FaceCueStringSetPicker.Show(GUIUtility.GUIToScreenRect(activator), AlsoNativeInLabel,
                labels, values,
                () => OthersOf(TtsLanguageCoachSettings.ReadVoiceInfo(path).NativeLanguages),
                code => WriteVoiceLanguages(path,
                    WithOtherToggled(TtsLanguageCoachSettings.ReadVoiceInfo(path).NativeLanguages, code)));
        }

        private void WriteVoiceLanguages(string path, IEnumerable<string> languages)
        {
            string abs = TtsEditorPaths.ToAbsoluteUnderProject(path);
            try
            {
                TtsVoiceStore.Rewrite(abs, new TtsVoiceInfo(languages));
                SetStatus($"Updated the native languages of '{Path.GetFileNameWithoutExtension(abs)}'.");
            }
            catch (Exception e)
            {
                SetError($"Couldn't update the voice's native languages: {e.Message}");
                FaceCueConsole.Error(
                    "Native Languages Not Updated.",
                    "The voice file could not be written, so its native languages are as they were. Check that the file " +
                    "is not read-only, then try again. The error is below.\n\n" + e,
                    null);
            }
            Repaint();
        }
    }
}
#endif
