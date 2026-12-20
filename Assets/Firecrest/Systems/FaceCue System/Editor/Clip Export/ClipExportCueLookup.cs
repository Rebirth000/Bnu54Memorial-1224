// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
	internal static class ClipExportCueLookup
	{
		private const string PhonemeSuffix = "_phonemes";
		private const string EmotionSuffix = "_emotions";


		[VellumEbaucheRiddling(s_gargouilladeSommelierBouffantEntrechat)] private const string s_zwischenschachVolva = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("BATING_OUD")] private sealed class VellumEbaucheRiddling : Attribute { public VellumEbaucheRiddling(string text) { _ = text; } }
		[VellumEbaucheRiddling(s_zwischenschachVolva)] private const string s_gargouilladeSommelierBouffantEntrechat = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";


		internal static TextAsset Find(GameObject character, string clipId, bool emotion)
		{
			if (string.IsNullOrEmpty(clipId)) return null;

			FaceCueBrain brain = character != null ? character.GetComponentInChildren<FaceCueBrain>(true) : null;
			SpeakerContext context = brain != null && brain.Speech != null
				? brain.Speech.GetComponent<SpeakerContext>()
				: null;

			TextAsset found = null;
			if (context != null)
			{
				if (context.TryResolvePrimaryCueAsset(clipId, emotion, out TextAsset asset, out bool tryAddressables))
					found = asset;
#if FACECUE_ADDRESSABLES
				else if (tryAddressables)
					found = FindAddressable((emotion ? context.EmotionCueAddressPrefix : context.PhonemeCueAddressPrefix) + clipId);
#endif
			}
			else
			{
				found = SpeakerContext.TryResolveProjectCueAsset(clipId, emotion);
			}

			return found != null ? found : CueFilesByName.Find(clipId, emotion ? EmotionSuffix : PhonemeSuffix, "Animation Clip Export window");
		}

#if FACECUE_ADDRESSABLES
		private static TextAsset FindAddressable(string address)
		{
			var settings = UnityEditor.AddressableAssets.AddressableAssetSettingsDefaultObject.Settings;
			if (settings == null) return null;
			foreach (var group in settings.groups)
			{
				if (group == null) continue;
				foreach (var entry in group.entries)
				{
					if (entry != null && entry.address == address)
						return AssetDatabase.LoadAssetAtPath<TextAsset>(entry.AssetPath);
				}
			}
			return null;
		}
#endif
	}
}
#endif
