// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.









#if FACECUE_YARN_SPINNER
#nullable enable
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using Yarn.Unity;
#if FACECUE_YARN_SPINNER_LOCALIZATION
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;
using Yarn.Unity.UnityLocalization;
#endif

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{
	internal static class YarnClipLocale
	{
		private const BindingFlags Members = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		private static bool _resolved;
		private static FieldInfo? _entries;
		private static FieldInfo? _useFallback;
		private static FieldInfo? _fallbackLocale;
		private static FieldInfo? _assetReference;
		private static MethodInfo? _referenceValid;
#if FACECUE_YARN_SPINNER_LOCALIZATION
		private static FieldInfo? _assetTable;
#endif


		internal static bool HideMembersForTests { get; set; }


		internal static bool FallbackMembersFound
		{
			get
			{
				Resolve();
				return _entries != null && _useFallback != null && _fallbackLocale != null;
			}
		}


		internal static bool AddressablesMembersFound
		{
			get
			{
				Resolve();
				return _assetReference != null && _referenceValid != null;
			}
		}

#if FACECUE_YARN_SPINNER_LOCALIZATION
		internal static bool UnityLocalizationMembersFound
		{
			get
			{
				Resolve();
				return _assetTable != null;
			}
		}
#endif



		internal static string? FallbackLocale(ILineProvider? provider, LocalizedLine line, AudioClip clip)
		{
			if (provider == null || line == null || clip == null) return null;
			if (provider is BuiltinLocalisedLineProvider builtIn) return FromBuiltIn(builtIn, line, clip);
#if FACECUE_YARN_SPINNER_LOCALIZATION
			if (provider is UnityLocalisedLineProvider unity) return FromUnityLocalization(unity, line);
#endif
			return null;
		}

		private static string? FromBuiltIn(BuiltinLocalisedLineProvider provider, LocalizedLine line, AudioClip clip)
		{
			YarnProject? project = provider.YarnProject;
			if (project == null) return null;

			string id = project.lineMetadata?.GetShadowLineSource(line.TextID) ?? line.TextID;
			Localization? voice = project.GetLocalization(provider.AssetLocaleCode);
			if (voice == null) return null;

			if (!voice.UsesAddressableAssets)
			{
				if (Holds(voice, id, clip)) return null;
				foreach (KeyValuePair<string, Localization> pair in project.localizations)
				{
					Localization other = pair.Value;
					if (other != null && other != voice && !other.UsesAddressableAssets && Holds(other, id, clip)) return pair.Key;
				}
				return null;
			}

			if (HasRecording(voice, id) != false) return null;
			string? fallback = FallbackLocaleOf(provider);
			if (fallback == null) return null;
			Localization? from = project.GetLocalization(fallback);
			if (from == null || from == voice) return null;
			bool proven = from.UsesAddressableAssets ? HasRecording(from, id) == true : Holds(from, id, clip);
			return proven ? CodeOf(project, from) : null;
		}


		private static bool Holds(Localization localization, string id, AudioClip clip)
		{
			var answer = localization.GetLocalizedObjectAsync<AudioClip>(id).GetAwaiter();
			return answer.IsCompleted && answer.GetResult() == clip;
		}



		private static bool? HasRecording(Localization localization, string id)
		{
			Resolve();
			if (HideMembersForTests || _entries == null || _assetReference == null || _referenceValid == null) return null;
			if (!(_entries.GetValue(localization) is IDictionary<string, Localization.LocalizationTableEntry> entries)) return null;
			if (!entries.TryGetValue(id, out Localization.LocalizationTableEntry? entry) || entry == null) return false;
			object? reference = _assetReference.GetValue(entry);
			return reference != null && _referenceValid.Invoke(reference, null) is bool valid && valid;
		}


		private static string? FallbackLocaleOf(BuiltinLocalisedLineProvider provider)
		{
			Resolve();
			if (HideMembersForTests || _useFallback == null || _fallbackLocale == null) return null;
			if (!(_useFallback.GetValue(provider) is bool on) || !on) return null;
			return _fallbackLocale.GetValue(provider) as string;
		}

		private static string? CodeOf(YarnProject project, Localization localization)
		{
			foreach (KeyValuePair<string, Localization> pair in project.localizations)
				if (pair.Value == localization) return pair.Key;
			return null;
		}

#if FACECUE_YARN_SPINNER_LOCALIZATION


		private static string? FromUnityLocalization(UnityLocalisedLineProvider provider, LocalizedLine line)
		{
			Resolve();
			if (HideMembersForTests || _assetTable == null) return null;
			if (!(_assetTable.GetValue(provider) is LocalizedAssetTable table) || table.IsEmpty) return null;
			var request = LocalizationSettings.AssetDatabase.GetTableEntryAsync(table.TableReference, ShadowSourceOf(line) ?? line.TextID,
				null, FallbackBehavior.UseFallback);
			if (!request.IsDone || request.Status != AsyncOperationStatus.Succeeded) return null;
			var found = request.Result;
			if (found.Entry == null || found.Table == null) return null;
			string from = found.Table.LocaleIdentifier.Code;
			return string.Equals(from, provider.LocaleCode, StringComparison.OrdinalIgnoreCase) ? null : from;
		}



		private static string? ShadowSourceOf(LocalizedLine line)
		{
			string[]? tags = line.Metadata;
			if (tags == null) return null;
			for (int i = 0; i < tags.Length; i++)
			{
				string tag = tags[i];
				if (tag != null && tag.StartsWith("shadow:", StringComparison.Ordinal)) return "line:" + tag.Substring("shadow:".Length);
			}
			return null;
		}
#endif

		private static void Resolve()
		{
			if (_resolved) return;
			_resolved = true;
			_entries = typeof(Localization).GetField("entries", Members);
			_useFallback = typeof(BuiltinLocalisedLineProvider).GetField("_useFallback", Members);
			_fallbackLocale = typeof(BuiltinLocalisedLineProvider).GetField("_fallbackLocaleCode", Members);
			_assetReference = typeof(Localization.LocalizationTableEntry).GetField("localizedAssetReference", Members);
			_referenceValid = _assetReference?.FieldType.GetMethod("RuntimeKeyIsValid", BindingFlags.Instance | BindingFlags.Public,
				null, Type.EmptyTypes, null);
#if FACECUE_YARN_SPINNER_LOCALIZATION
			_assetTable = typeof(UnityLocalisedLineProvider).GetField("assetTable", Members);
#endif
		}
	}
}
#endif
