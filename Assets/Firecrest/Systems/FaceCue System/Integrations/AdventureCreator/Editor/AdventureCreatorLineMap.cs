// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable
















#if UNITY_EDITOR && FACECUE_ADVENTURE_CREATOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

#if FACECUE_ADVENTURE_CREATOR_LOCALIZATION
using Firecrest.Systems.FaceCue.Integrations.Localization;
#endif

namespace Firecrest.Systems.FaceCue.Integrations.AdventureCreator
{

    internal enum AdventureCreatorLocaleMode
    {

        AutoSync = 0,


        ByName = 1,


        Manual = 2,
    }


    internal readonly struct AdventureCreatorLocaleChoice
    {
        internal readonly AdventureCreatorLocaleMode Mode;


        internal readonly string ManualCode;

        internal AdventureCreatorLocaleChoice(AdventureCreatorLocaleMode mode, string manualCode)
        {
            Mode = mode;
            ManualCode = manualCode ?? "";
        }
    }

    internal sealed class AdventureCreatorLineMap
    {
        internal enum Match
        {
            None,
            Found,
            Duplicate,
        }


        internal enum LocalizedText
        {

            None,


            NotRead,


            NoLocale,


            NoText,
        }

        internal readonly struct Line
        {
            internal readonly string Text;
            internal readonly bool HadFilledIn;
            internal readonly bool HadRuntimeValues;
            internal readonly bool HadUnknownTokens;


            internal readonly bool HadSkippedExpressions;

            internal readonly LocalizedText Localized;


            internal readonly string? Language;

            internal Line(string text, bool hadFilledIn, bool hadRuntimeValues, bool hadUnknownTokens,
                LocalizedText localized = LocalizedText.None, string? language = null, bool hadSkippedExpressions = false)
            {
                Text = text;
                HadFilledIn = hadFilledIn;
                HadRuntimeValues = hadRuntimeValues;
                HadUnknownTokens = hadUnknownTokens;
                HadSkippedExpressions = hadSkippedExpressions;
                Localized = localized;
                Language = language;
            }

            internal static Line Unread(LocalizedText why) => new Line("", false, false, false, why);
        }

        internal sealed class Counts
        {
            internal int InvalidNames;
            internal int ClipsWithFilledIn;
            internal int ClipsWithRuntimeValues;
            internal int ClipsWithUnknownTokens;
            internal int ClipsWithSkippedExpressions;

            internal int ClipsThatMayDiffer;

            internal void CountClip(Line line)
            {
                if (line.HadFilledIn) ClipsWithFilledIn++;
                if (line.HadRuntimeValues) ClipsWithRuntimeValues++;
                if (line.HadUnknownTokens) ClipsWithUnknownTokens++;
                if (line.HadSkippedExpressions) ClipsWithSkippedExpressions++;
                if (line.HadFilledIn || line.HadRuntimeValues || line.HadUnknownTokens || line.HadSkippedExpressions)
                    ClipsThatMayDiffer++;
            }
        }

        private static readonly StringComparer PathComparer =
            Application.platform == RuntimePlatform.LinuxEditor ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase;

        private readonly Dictionary<string, Line> _byName = new Dictionary<string, Line>(StringComparer.Ordinal);
        private readonly HashSet<string> _duplicateNames = new HashSet<string>(StringComparer.Ordinal);
        private readonly Dictionary<string, Line> _byAsset = new Dictionary<string, Line>(PathComparer);
        private readonly HashSet<string> _duplicateAssets = new HashSet<string>(PathComparer);
        private readonly Dictionary<string, Line> _playSpeech = new Dictionary<string, Line>(PathComparer);
        private readonly HashSet<string> _duplicatePlaySpeech = new HashSet<string>(PathComparer);

#if FACECUE_ADVENTURE_CREATOR_LOCALIZATION
        private UnityEngine.Localization.Locale? _locale;
#endif


        internal bool MatchesByAsset { get; private set; }


        internal bool HasLocalizedLines { get; private set; }


        internal bool HasSharedPlaySpeech { get; private set; }

        internal int Count => (MatchesByAsset ? _byAsset.Count : _byName.Count) + _playSpeech.Count;




        internal Match TryGet(string audioFile, out Line line)
        {
            if (_playSpeech.Count > 0 || _duplicatePlaySpeech.Count > 0)
            {
                string full = Path.GetFullPath(audioFile);
                if (_duplicatePlaySpeech.Contains(full))
                {
                    line = default;
                    return Match.Duplicate;
                }
                if (_playSpeech.TryGetValue(full, out line))
                {

                    if (FromSpeechManager(audioFile, out _) == Match.None) return Match.Found;
                    line = default;
                    return Match.Duplicate;
                }
            }
            return FromSpeechManager(audioFile, out line);
        }

        private Match FromSpeechManager(string audioFile, out Line line)
        {
            if (MatchesByAsset)
            {
                string full = Path.GetFullPath(audioFile);
                if (_duplicateAssets.Contains(full))
                {
                    line = default;
                    return Match.Duplicate;
                }
                return _byAsset.TryGetValue(full, out line) ? Match.Found : Match.None;
            }

            string name = Path.GetFileNameWithoutExtension(audioFile);
            if (_duplicateNames.Contains(name))
            {
                line = default;
                return Match.Duplicate;
            }
            return _byName.TryGetValue(name, out line) ? Match.Found : Match.None;
        }

        private void AddName(string name, Line line)
        {
            if (_duplicateNames.Contains(name)) return;
            if (_byName.Remove(name))
            {
                _duplicateNames.Add(name);
                return;
            }
            _byName.Add(name, line);
        }

        private void AddAsset(string fullPath, Line line)
        {
            if (_duplicateAssets.Contains(fullPath)) return;
            if (_byAsset.Remove(fullPath))
            {
                _duplicateAssets.Add(fullPath);
                return;
            }
            _byAsset.Add(fullPath, line);
        }

        private void AddPlaySpeech(string fullPath, Line line)
        {
            if (_duplicatePlaySpeech.Contains(fullPath)) return;
            if (_playSpeech.Remove(fullPath))
            {
                _duplicatePlaySpeech.Add(fullPath);
                return;
            }
            _playSpeech.Add(fullPath, line);
        }








        internal static AdventureCreatorLineMap Build(AdventureCreatorManagers managers, int language, Counts counts,
            IReadOnlyDictionary<string, string>? addressIndex, AdventureCreatorLocaleChoice localeChoice = default,
            bool convertExpressions = false)
        {
            var map = new AdventureCreatorLineMap();
            AC.SpeechManager? speech = managers.Speech;
            if (speech == null || speech.lines == null) return map;
#if FACECUE_ADVENTURE_CREATOR_LOCALIZATION
            map._locale = AdventureCreatorLocalization.LocaleFor(localeChoice, speech, language);
#endif

            var byId = new Dictionary<int, AC.SpeechLine>();
            foreach (AC.SpeechLine line in speech.lines)
                if (line != null && !byId.ContainsKey(line.lineID)) byId.Add(line.lineID, line);

            AC.ReferenceSpeechFiles mode = speech.referenceSpeechFiles;
            map.MatchesByAsset = mode == AC.ReferenceSpeechFiles.ByDirectReference
                || (mode == AC.ReferenceSpeechFiles.ByAddressable && addressIndex != null);
            string languageEnding = language > 0 && speech.Languages != null && language < speech.Languages.Count
                ? "_" + speech.Languages[language].name
                : "";
            var cleaner = new AdventureCreatorTextCleaner(byId, managers.Variables, language, convertExpressions);

            using (managers.PutInKickStarter())
            {
                foreach (AC.SpeechLine line in speech.lines)
                {
                    if (line == null || line.textType != AC.AC_TextType.Speech) continue;

                    if (mode == AC.ReferenceSpeechFiles.ByDirectReference)
                    {
                        AudioClip? clip = ClipFor(line, language);
                        if (clip == null) continue;
                        string assetPath = AssetDatabase.GetAssetPath(clip);
                        if (string.IsNullOrEmpty(assetPath)) continue;
                        map.AddAsset(Path.GetFullPath(assetPath), map.LineFor(line, cleaner, SpeakerOf(line, managers)));
                        continue;
                    }

                    if (line.SeparatePlayerAudio())
                    {

                        foreach (AC.PlayerPrefab prefab in Players(managers))
                        {
                            AC.Player? player = prefab != null ? prefab.EditorPrefab : null;
                            if (player == null)
                            {
                                counts.InvalidNames++;
                                continue;
                            }
                            map.AddByMode(mode, line.GetFilename(player.name) + languageEnding, speech, addressIndex,
                                map.LineFor(line, cleaner, player.name));
                        }
                        continue;
                    }

                    string name = line.GetFilename();

                    if (mode == AC.ReferenceSpeechFiles.ByAddressable) name += languageEnding;
                    map.AddByMode(mode, name, speech, addressIndex, map.LineFor(line, cleaner, SpeakerOf(line, managers)));
                }
            }

#if FACECUE_ADVENTURE_CREATOR_LOCALIZATION && FACECUE_ADDRESSABLES

            foreach (AdventureCreatorLocalization.PlaySpeechLine played in AdventureCreatorLocalization.PlaySpeechLines(map._locale))
                map.AddPlaySpeech(played.AudioPath, FromEntry(played.Text, cleaner, null, LanguageCode(played.Locale)));
            map.HasSharedPlaySpeech = AdventureCreatorLocalization.AnySharedPlaySpeechClip();
#endif
            return map;
        }

        private void AddByMode(AC.ReferenceSpeechFiles mode, string name, AC.SpeechManager speech,
            IReadOnlyDictionary<string, string>? addressIndex, Line line)
        {
            if (mode == AC.ReferenceSpeechFiles.ByAddressable && addressIndex != null)
            {
                if (addressIndex.TryGetValue(speech.speechAddressablesPrefix + name, out string? fullPath)) AddAsset(fullPath, line);
                return;
            }
            AddName(name, line);
        }

        private static AudioClip? ClipFor(AC.SpeechLine line, int language)
        {
            if (language <= 0) return line.customAudioClip;
            List<AudioClip>? translated = line.customTranslationAudioClips;
            return translated != null && translated.Count >= language ? translated[language - 1] : null;
        }

        private static IEnumerable<AC.PlayerPrefab> Players(AdventureCreatorManagers managers)
        {
            if (managers.Settings == null || managers.Settings.players == null) yield break;
            foreach (AC.PlayerPrefab prefab in managers.Settings.players) yield return prefab;
        }



        private static string? SpeakerOf(AC.SpeechLine line, AdventureCreatorManagers managers)
        {
            if (string.IsNullOrEmpty(line.owner)) return "Narrator";
            if (line.isPlayer && line.owner == "Player")
            {
                AC.SettingsManager? settings = managers.Settings;
                if (settings != null && settings.playerSwitching == AC.PlayerSwitching.DoNotAllow && settings.PlayerPrefab != null)
                {
                    AC.Player? only = settings.PlayerPrefab.EditorPrefab;
                    if (only != null) return only.name;
                }
                return null;
            }
            return line.owner;
        }

        private Line LineFor(AC.SpeechLine line, AdventureCreatorTextCleaner cleaner, string? speaker)
        {
            if (UsesLocalization(line))
            {
                HasLocalizedLines = true;
#if FACECUE_ADVENTURE_CREATOR_LOCALIZATION
                if (_locale == null) return Line.Unread(LocalizedText.NoLocale);
                return FromEntry(AdventureCreatorLocalization.Read(line, _locale), cleaner, speaker, null);
#else
                return Line.Unread(LocalizedText.NotRead);
#endif
            }
            AdventureCreatorTextCleaner.Result cleaned = cleaner.Clean(cleaner.RawText(line), speaker);
            return new Line(cleaned.Text, cleaned.FilledIn, cleaned.RuntimeValues, cleaned.UnknownTokens,
                hadSkippedExpressions: cleaned.SkippedExpressions);
        }

#if FACECUE_ADVENTURE_CREATOR_LOCALIZATION

        private static Line FromEntry(LocalizedEntryText entry, AdventureCreatorTextCleaner cleaner, string? speaker,
            string? language)
        {
            if (!entry.Found) return Line.Unread(LocalizedText.NoText);
            AdventureCreatorTextCleaner.Result cleaned = cleaner.Clean(entry.Text, speaker);
            return new Line(cleaned.Text, cleaned.FilledIn || entry.FilledIn > 0, cleaned.RuntimeValues || entry.LeftOut > 0,
                cleaned.UnknownTokens, LocalizedText.None, language, cleaned.SkippedExpressions);
        }


        private static string? LanguageCode(UnityEngine.Localization.Locale locale)
        {
            string? code = locale.Identifier.CultureInfo?.TwoLetterISOLanguageName;
            if (string.IsNullOrEmpty(code))
            {
                code = locale.Identifier.Code;
                int dash = code.IndexOf('-');
                if (dash > 0) code = code.Substring(0, dash);
            }
            return string.IsNullOrEmpty(code) ? null : code!.ToLowerInvariant();
        }

        private static bool UsesLocalization(AC.SpeechLine line) => AdventureCreatorLocalization.RelyOnLocalization(line);
#else

        private static readonly FieldInfo? UseLocalizedString =
            typeof(AC.SpeechLine).GetField("useLocalizedString", BindingFlags.Public | BindingFlags.Instance);

        private static bool UsesLocalization(AC.SpeechLine line)
            => UseLocalizedString != null && UseLocalizedString.GetValue(line) is bool on && on;
#endif
    }

    internal sealed class AdventureCreatorTextCleaner
    {
        internal readonly struct Result
        {
            internal readonly string Text;
            internal readonly bool FilledIn;
            internal readonly bool RuntimeValues;
            internal readonly bool UnknownTokens;
            internal readonly bool SkippedExpressions;

            internal Result(string text, bool filledIn, bool runtimeValues, bool unknownTokens, bool skippedExpressions = false)
            {
                Text = text;
                FilledIn = filledIn;
                RuntimeValues = runtimeValues;
                UnknownTokens = unknownTokens;
                SkippedExpressions = skippedExpressions;
            }
        }

        private static readonly Regex LineToken = new Regex(@"\[line:(-?\d+)\]");
        private static readonly Regex VarToken = new Regex(@"\[var:(-?\d+)\]");
        private const string SpeakerToken = "[speaker]";
        private static readonly Regex RuntimeToken =
            new Regex(@"\[(?:localvar|compvar|param|paramlabel|paramval|timer|scene|token):[^\]]*\]");
        private static readonly Regex FlowToken = new Regex(@"\[(?:wait|hold|continue)(?::[^\]]*)?\]");

        private static readonly Regex ExpressionToken = new Regex(@"\[expression:([^\]]*)\]");

        private static readonly Regex KeyedToken = new Regex(@"\[[A-Za-z_][A-Za-z0-9_]*:[^\]]*\]");
        private static readonly Regex Spaces = new Regex(@"[ \t]{2,}");


        private const int MaxLineDepth = 8;

        private readonly IReadOnlyDictionary<int, AC.SpeechLine> _lines;
        private readonly AC.VariablesManager? _variables;
        private readonly int _language;
        private readonly bool _convertExpressions;

        internal AdventureCreatorTextCleaner(IReadOnlyDictionary<int, AC.SpeechLine> lines, AC.VariablesManager? variables, int language,
            bool convertExpressions = false)
        {
            _lines = lines;
            _variables = variables;
            _language = language;
            _convertExpressions = convertExpressions;
        }


        internal string RawText(AC.SpeechLine line)
        {
            if (_language <= 0) return line.text ?? "";
            List<string>? translations = line.translationText;
            return translations != null && translations.Count >= _language ? translations[_language - 1] ?? "" : "";
        }




        internal Result Clean(string? raw, string? speaker)
        {
            if (string.IsNullOrEmpty(raw)) return new Result("", false, false, false);
            string text = raw!;
            bool filledIn = false, runtime = false;

            for (int depth = 0; depth < MaxLineDepth && LineToken.IsMatch(text); depth++)
            {
                text = LineToken.Replace(text, m =>
                {
                    if (!int.TryParse(m.Groups[1].Value, out int id) || !_lines.TryGetValue(id, out AC.SpeechLine other))
                        return m.Value;
                    string inserted = RawText(other);
                    return string.IsNullOrEmpty(inserted) ? m.Value : inserted;
                });
            }

            text = VarToken.Replace(text, m =>
            {
                string? value = VariableValue(m.Groups[1].Value);
                if (value == null) return m.Value;
                filledIn = true;
                return value;
            });

            if (text.Contains(SpeakerToken))
            {
                if (speaker != null) filledIn = true;
                else runtime = true;
                text = text.Replace(SpeakerToken, speaker ?? "");
            }

            if (RuntimeToken.IsMatch(text))
            {
                runtime = true;
                text = RuntimeToken.Replace(text, "");
            }

            text = FlowToken.Replace(text, "");
            text = Expressions(text, out bool skippedExpressions);

            bool unknown = KeyedToken.IsMatch(text);
            if (unknown) text = KeyedToken.Replace(text, "");

            text = text.Replace('\n', ' ').Replace('\r', ' ');
            text = Spaces.Replace(text, " ").Trim();
            return new Result(text, filledIn, runtime, unknown, skippedExpressions);
        }



        private string Expressions(string text, out bool skipped)
        {
            skipped = false;
            MatchCollection tokens = ExpressionToken.Matches(text);
            if (tokens.Count == 0) return text;
            if (!_convertExpressions) return ExpressionToken.Replace(text, "");

            var converted = new StringBuilder(text.Length + tokens.Count * 16);
            converted.Append(text, 0, tokens[0].Index);
            for (int i = 0; i < tokens.Count; i++)
            {
                Match token = tokens[i];
                int start = token.Index + token.Length;
                int end = i + 1 < tokens.Count ? tokens[i + 1].Index : text.Length;
                string label = token.Groups[1].Value.Trim();
                switch (AdventureCreatorExpressionNames.Classify(label))
                {
                    case AdventureCreatorExpressionKind.Emotion:
                        Wrap(converted, text, start, end, label);
                        break;
                    case AdventureCreatorExpressionKind.Thinking:
                        Wrap(converted, text, start, end, AdventureCreatorExpressionNames.ThinkingTag);
                        break;
                    case AdventureCreatorExpressionKind.Skipped:
                        skipped = true;
                        converted.Append(text, start, end - start);
                        break;
                    default:
                        converted.Append(text, start, end - start);
                        break;
                }
            }
            return converted.ToString();
        }


        private static void Wrap(StringBuilder into, string text, int start, int end, string tag)
        {
            int first = start;
            while (first < end && char.IsWhiteSpace(text[first])) first++;
            int last = end;
            while (last > first && char.IsWhiteSpace(text[last - 1])) last--;
            into.Append(text, start, first - start);
            if (last > first)
            {
                into.Append('<').Append(tag).Append('>');
                into.Append(text, first, last - first);
                into.Append("</").Append(tag).Append('>');
            }
            into.Append(text, last, end - last);
        }


        private string? VariableValue(string idText)
        {
            if (_variables == null || !int.TryParse(idText, out int id)) return null;
            AC.GVar? variable = _variables.GetVariable(id);
            if (variable == null) return null;
            try
            {
                return variable.GetValue(_language);
            }
            catch (Exception)
            {

                return variable.GetValue(0);
            }
        }
    }
}
#endif
