// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable









#if UNITY_EDITOR && FACECUE_ADVENTURE_CREATOR && FACECUE_ADVENTURE_CREATOR_LOCALIZATION
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine.Localization;

using Firecrest.Systems.FaceCue.Integrations.Localization;

namespace Firecrest.Systems.FaceCue.Integrations.AdventureCreator
{
    internal static class AdventureCreatorLocalization
    {

        internal readonly struct PlaySpeechLine
        {
            internal readonly string AudioPath;
            internal readonly LocalizedEntryText Text;
            internal readonly Locale Locale;

            internal PlaySpeechLine(string audioPath, LocalizedEntryText text, Locale locale)
            {
                AudioPath = audioPath;
                Text = text;
                Locale = locale;
            }
        }

        internal static bool RelyOnLocalization(AC.SpeechLine line) => line.useLocalizedString;

        internal static bool AutoSyncOn(AC.SpeechManager speech) => speech.autoSyncLocaleWithLanguage;





        internal static Locale? LocaleFor(AdventureCreatorLocaleChoice choice, AC.SpeechManager speech, int language)
        {
            switch (choice.Mode)
            {
                case AdventureCreatorLocaleMode.ByName:
                    return LocalizationTables.LocaleNamed(LanguageName(speech, language));
                case AdventureCreatorLocaleMode.Manual:
                    return LocalizationTables.LocaleWithCode(choice.ManualCode);
                default:
                    return LocalizationTables.LocaleAt(language);
            }
        }


        internal static Locale? AutoSyncLocale(int language) => LocalizationTables.LocaleAt(language);

        internal static string LanguageName(AC.SpeechManager speech, int language)
            => speech.Languages != null && language >= 0 && language < speech.Languages.Count && speech.Languages[language] != null
                ? speech.Languages[language].name ?? ""
                : "";


        internal static LocalizedEntryText Read(AC.SpeechLine line, Locale locale) => LocalizationTables.Read(line.localizedString, locale);



        internal static string Label(Locale locale)
        {
            string code = "(" + locale.Identifier.Code + ")";
            string name = locale.LocaleName ?? "";
            return name.Contains(code) ? name : (name + " " + code).Trim();
        }

#if FACECUE_ADDRESSABLES








        internal static List<PlaySpeechLine> PlaySpeechLines(Locale? paired)
        {
            var found = new List<PlaySpeechLine>();
            foreach (Locale locale in LocalizationTables.Locales())
            {
                if (locale == null) continue;
                foreach (LocalizedMetadataEntry<AC.SpeechMetadata> entry in LocalizationTables.EntriesWithMetadata<AC.SpeechMetadata>(locale))
                {
                    if (entry.Shared && locale != paired) continue;
                    string? guid = entry.Metadata.AudioClipReference?.AssetGUID;
                    if (string.IsNullOrEmpty(guid)) continue;
                    string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                    if (string.IsNullOrEmpty(assetPath)) continue;
                    found.Add(new PlaySpeechLine(Path.GetFullPath(assetPath), LocalizationTables.Read(entry.Table, entry.Entry, locale),
                        locale));
                }
            }
            return found;
        }


        internal static bool AnySharedPlaySpeechClip()
        {
            foreach (Locale locale in LocalizationTables.Locales())
            {
                if (locale == null) continue;
                foreach (LocalizedMetadataEntry<AC.SpeechMetadata> entry in LocalizationTables.EntriesWithMetadata<AC.SpeechMetadata>(locale))
                    if (entry.Shared) return true;
            }
            return false;
        }
#endif
    }
}
#endif
