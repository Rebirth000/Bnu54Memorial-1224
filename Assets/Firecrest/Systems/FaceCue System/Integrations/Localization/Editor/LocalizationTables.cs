// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable







#if UNITY_EDITOR && FACECUE_LOCALIZATION
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

using UnityEditor.Localization;
using UnityEngine.Localization;
using UnityEngine.Localization.Metadata;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.SmartFormat;
using UnityEngine.Localization.SmartFormat.Core.Extensions;
using UnityEngine.Localization.SmartFormat.Core.Parsing;
using UnityEngine.Localization.SmartFormat.Extensions;
using UnityEngine.Localization.SmartFormat.PersistentVariables;
using UnityEngine.Localization.Tables;

namespace Firecrest.Systems.FaceCue.Integrations.Localization
{

    internal enum LocalizedEntryState
    {

        Found,


        NoReference,


        NoCollection,


        NoTableForLocale,


        NoEntry,


        NoText,
    }


    internal readonly struct LocalizedEntryText
    {

        public readonly LocalizedEntryState State;


        public readonly string Text;


        public readonly int FilledIn;


        public readonly int LeftOut;






        public LocalizedEntryText(LocalizedEntryState state, string text, int filledIn, int leftOut)
        {
            State = state;
            Text = text;
            FilledIn = filledIn;
            LeftOut = leftOut;
        }


        public bool Found => State == LocalizedEntryState.Found;

        internal static LocalizedEntryText Missing(LocalizedEntryState state) => new LocalizedEntryText(state, "", 0, 0);
    }



    internal readonly struct LocalizedMetadataEntry<T> where T : class, IMetadata
    {

        public readonly TableReference Table;


        public readonly TableEntryReference Entry;


        public readonly string Key;


        public readonly T Metadata;


        public readonly bool Shared;







        public LocalizedMetadataEntry(TableReference table, TableEntryReference entry, string key, T metadata, bool shared)
        {
            Table = table;
            Entry = entry;
            Key = key;
            Metadata = metadata;
            Shared = shared;
        }
    }





    internal static class LocalizationTables
    {

        private const int MaxNesting = 8;


        private static readonly Regex CompositePlaceholder = new Regex(@"\{\d+(,[^{}:]*)?(:[^{}]*)?\}", RegexOptions.CultureInvariant);





        public static IReadOnlyList<Locale> Locales() => LocalizationEditorSettings.GetLocales();




        public static Locale? LocaleAt(int index)
        {
            IReadOnlyList<Locale> locales = Locales();
            return index >= 0 && index < locales.Count ? locales[index] : null;
        }








        public static Locale? LocaleNamed(string? name)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            string wanted = name!.Trim();
            IReadOnlyList<Locale> locales = Locales();
            foreach (Locale locale in locales)
            {
                if (locale != null && string.Equals(locale.LocaleName?.Trim(), wanted, StringComparison.OrdinalIgnoreCase))
                    return locale;
            }

            Locale? byLanguage = null;
            foreach (Locale locale in locales)
            {
                if (locale == null || !SpeaksLanguageNamed(locale, wanted)) continue;
                if (byLanguage != null) return null;
                byLanguage = locale;
            }
            return byLanguage;
        }





        public static bool NameMatches(Locale locale, string? name)
        {
            if (locale == null || string.IsNullOrWhiteSpace(name)) return false;
            string wanted = name!.Trim();
            return string.Equals(locale.LocaleName?.Trim(), wanted, StringComparison.OrdinalIgnoreCase)
                || SpeaksLanguageNamed(locale, wanted);
        }


        private static bool SpeaksLanguageNamed(Locale locale, string name)
        {
            System.Globalization.CultureInfo? culture = locale.Identifier.CultureInfo;
            if (culture == null) return false;
            System.Globalization.CultureInfo language = culture.IsNeutralCulture || culture.Parent == null
                || culture.Parent == System.Globalization.CultureInfo.InvariantCulture ? culture : culture.Parent;
            return string.Equals(language.EnglishName, name, StringComparison.OrdinalIgnoreCase);
        }




        public static Locale? LocaleWithCode(string? code)
        {
            if (string.IsNullOrEmpty(code)) return null;
            foreach (Locale locale in Locales())
            {
                if (locale != null && string.Equals(locale.Identifier.Code, code, StringComparison.OrdinalIgnoreCase))
                    return locale;
            }
            return null;
        }








        public static LocalizedEntryText Read(LocalizedString? text, Locale locale)
        {
            if (text == null || text.IsEmpty) return LocalizedEntryText.Missing(LocalizedEntryState.NoReference);
            return Read(text.TableReference, text.TableEntryReference, text.LocaleOverride != null ? text.LocaleOverride : locale,
                text.Count > 0 ? text : null, 0);
        }







        public static LocalizedEntryText Read(TableReference table, TableEntryReference entry, Locale locale,
            IVariableGroup? localVariables = null)
            => Read(table, entry, locale, localVariables, 0);







        public static StringTableEntry? FindEntry(TableReference table, TableEntryReference entry, LocaleIdentifier locale,
            out LocalizedEntryState state)
        {
            if (table.ReferenceType == TableReference.Type.Empty || entry.ReferenceType == TableEntryReference.Type.Empty)
            {
                state = LocalizedEntryState.NoReference;
                return null;
            }

            StringTableCollection collection = LocalizationEditorSettings.GetStringTableCollection(table);
            if (collection == null)
            {
                state = LocalizedEntryState.NoCollection;
                return null;
            }

            if (!(collection.GetTable(locale) is StringTable localeTable))
            {
                state = LocalizedEntryState.NoTableForLocale;
                return null;
            }

            StringTableEntry found = localeTable.GetEntryFromReference(entry);
            state = found == null ? LocalizedEntryState.NoEntry : LocalizedEntryState.Found;
            return found;
        }









        public static List<LocalizedMetadataEntry<T>> EntriesWithMetadata<T>(Locale locale) where T : class, IMetadata
        {
            var found = new List<LocalizedMetadataEntry<T>>();
            foreach (StringTableCollection collection in LocalizationEditorSettings.GetStringTableCollections())
            {
                if (collection == null || collection.SharedData == null) continue;
                var localeTable = collection.GetTable(locale.Identifier) as StringTable;

                foreach (SharedTableData.SharedTableEntry shared in collection.SharedData.Entries)
                {
                    T? own = localeTable?.GetEntry(shared.Id)?.GetMetadata<T>();
                    T? fromShared = own == null ? shared.Metadata?.GetMetadata<T>() : null;
                    if (own == null && fromShared == null) continue;

                    found.Add(new LocalizedMetadataEntry<T>(collection.TableCollectionNameReference, shared.Id, shared.Key,
                        own ?? fromShared!, own == null));
                }
            }
            return found;
        }






        public static string? AssetGuid(TableReference table, TableEntryReference entry, LocaleIdentifier locale)
        {
            if (table.ReferenceType == TableReference.Type.Empty || entry.ReferenceType == TableEntryReference.Type.Empty)
                return null;
            AssetTableCollection collection = LocalizationEditorSettings.GetAssetTableCollection(table);
            if (collection == null || !(collection.GetTable(locale) is AssetTable localeTable)) return null;
            string? guid = localeTable.GetEntryFromReference(entry)?.Guid;
            return string.IsNullOrEmpty(guid) ? null : guid;
        }

        private static LocalizedEntryText Read(TableReference table, TableEntryReference entry, Locale locale,
            IVariableGroup? localVariables, int depth)
        {
            StringTableEntry? found = FindEntry(table, entry, locale.Identifier, out LocalizedEntryState state);
            if (found == null) return LocalizedEntryText.Missing(state);

            string raw = found.Value ?? "";
            if (raw.Trim().Length == 0) return LocalizedEntryText.Missing(LocalizedEntryState.NoText);

            int filled = 0;
            int leftOut = 0;
            string text = found.IsSmart
                ? FillSmart(raw, locale, localVariables, depth, ref filled, ref leftOut)
                : CompositePlaceholder.Replace(raw, _ =>
                {
                    leftOut++;
                    return "";
                });

            return text.Trim().Length == 0
                ? new LocalizedEntryText(LocalizedEntryState.NoText, "", filled, leftOut)
                : new LocalizedEntryText(LocalizedEntryState.Found, text, filled, leftOut);
        }

        private static string FillSmart(string format, Locale locale, IVariableGroup? localVariables, int depth,
            ref int filled, ref int leftOut)
        {
            SmartFormatter formatter = Formatter();
            Format parsed;
            try
            {
                parsed = formatter.Parser.ParseFormat(format, formatter.GetNotEmptyFormatterExtensionNames());
            }
            catch (Exception)
            {

                leftOut++;
                return "";
            }

            var text = new StringBuilder(format.Length);
            try
            {
                foreach (FormatItem item in parsed.Items)
                {
                    if (item is Placeholder placeholder)
                    {
                        string? value = FillPlaceholder(placeholder, formatter, locale, localVariables, depth,
                            ref filled, ref leftOut);
                        if (value == null) leftOut++;
                        else
                        {
                            filled++;
                            text.Append(value);
                        }
                    }
                    else
                    {
                        text.Append(item.ToString());
                    }
                }
            }
            finally
            {
                parsed.ReleaseToPool();
            }
            return text.ToString();
        }



        private static string? FillPlaceholder(Placeholder placeholder, SmartFormatter formatter, Locale locale,
            IVariableGroup? localVariables, int depth, ref int filled, ref int leftOut)
        {
            List<Selector> selectors = placeholder.Selectors;
            if (selectors.Count == 0) return null;

            IVariable? variable = Resolve(selectors, formatter, localVariables);
            if (variable == null) return null;

            if (variable is LocalizedString nested)
            {
                if (depth >= MaxNesting) return null;
                if (nested.IsEmpty) return null;
                LocalizedEntryText inner = Read(nested.TableReference, nested.TableEntryReference,
                    nested.LocaleOverride != null ? nested.LocaleOverride : locale, nested.Count > 0 ? nested : null, depth + 1);
                if (!inner.Found) return null;
                filled += inner.FilledIn;
                leftOut += inner.LeftOut;
                return inner.Text;
            }

            object value;
            try
            {
                value = variable.GetSourceValue(null);
            }
            catch (Exception)
            {
                return null;
            }



            Selector first = selectors[0];
            Selector last = selectors[selectors.Count - 1];
            string written = placeholder.baseString;
            string positional = written.Substring(placeholder.startIndex, first.startIndex - placeholder.startIndex)
                + "0" + written.Substring(last.endIndex, placeholder.endIndex - last.endIndex);
            try
            {
                return formatter.Format(locale, positional, value);
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static IVariable? Resolve(List<Selector> selectors, SmartFormatter formatter, IVariableGroup? localVariables)
        {
            string head = selectors[0].RawText;
            IVariable? current = null;
            IVariableGroup? group = null;

            if (localVariables != null && localVariables.TryGetValue(head, out IVariable local)) current = local;
            else if (GlobalGroups(formatter) is PersistentVariablesSource globals
                     && globals.TryGetValue(head, out VariablesGroupAsset globalGroup))
                group = globalGroup;
            else
                return null;

            for (int i = 1; i < selectors.Count; i++)
            {
                if (group == null && current is IVariableGroup asGroup) group = asGroup;
                if (group == null || !group.TryGetValue(selectors[i].RawText, out IVariable next)) return null;
                current = next;
                group = null;
            }


            return current is IVariableGroup && !(current is LocalizedString) ? null : current;
        }

        private static PersistentVariablesSource? GlobalGroups(SmartFormatter formatter)
        {
            foreach (ISource source in formatter.SourceExtensions)
            {
                if (source is PersistentVariablesSource variables) return variables;
            }
            return null;
        }



        private static SmartFormatter Formatter()
        {
            LocalizationSettings settings = LocalizationEditorSettings.ActiveLocalizationSettings;
            SmartFormatter? projects = settings != null ? settings.GetStringDatabase()?.SmartFormatter : null;
            return projects ?? (s_defaultFormatter ??= Smart.CreateDefaultSmartFormat());
        }

        private static SmartFormatter? s_defaultFormatter;
    }
}
#endif
