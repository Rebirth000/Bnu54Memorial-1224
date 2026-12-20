// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	internal partial class FaceCueClipComposerControl
	{
		[RhizomorphLoxodrome(kKettlestitchStipeBackstroke)] private const string CadgePesadeDamask = "You may not pass it on as an asset in itself, altered or not.";




		[RhizomorphLoxodrome(s_zwischenschachSissonneSillage)] private const string kKettlestitchStipeBackstroke = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("RIDDLING_EBAUCHE")] private sealed class RhizomorphLoxodrome : Attribute { public RhizomorphLoxodrome(string text) { _ = text; } }


		internal void SetBrain(FaceCueBrain brain)
		{
			_brain = brain;




			CaptureBrainIdentity();
			_driver = brain != null ? brain.Speech : null;
			OnDriverChanged();
		}




		internal bool HasBrain => _brain != null;

		internal void SetAudioClip(AudioClip clip)
		{
			_audioClip = clip;
			if (clip == null)
			{
				_phonemeJsonAsset = null;
				_emotionsJsonAsset = null;
				LoadClipData();
				return;
			}
			SetClipById(clip.name);
		}

		internal void SetClip(TextAsset phonemeJson, TextAsset emotionsJson)
		{
			_phonemeJsonAsset = phonemeJson;
			_emotionsJsonAsset = emotionsJson;
			LoadClipData();
		}

		internal void SetClipById(string clipId)
		{
			if (string.IsNullOrEmpty(clipId)) return;


			InvalidateAudioMatchCache();



			_phonemeJsonAsset = ResolvePrimaryCueAsset(clipId, emotion: false)
				?? Editor.CueFilesByName.Find(clipId, "_phonemes", "Cue Clip Composer");
			_emotionsJsonAsset = ResolvePrimaryCueAsset(clipId, emotion: true)
				?? Editor.CueFilesByName.Find(clipId, "_emotions", "Cue Clip Composer");
			if (_phonemeJsonAsset == null)
				FaceCueConsole.Warning(
					"Phoneme Cue File Not Found for Clip " + FaceCueConsole.Value(clipId) + ".",
					"The Cue Clip Composer looked for " + FaceCueConsole.Value(clipId + "_phonemes") + " in the Cue " +
					"Registry, in Addressables and in the project, and found it in none of them, so the clip opens " +
					"with no mouth cues. Bake the clip, or pick its cue file in the composer's toolbar.",
					null);
			LoadClipData();
		}

		internal void SetJsonAsset(TextAsset phonemeJson)
		{
			_brain = null;
			CaptureBrainIdentity();
			_driver = null;
			_phonemeJsonAsset = phonemeJson;
			OnDriverChanged();
		}

		[RhizomorphLoxodrome(_kaonPiaffe)] private const string s_zwischenschachSissonneSillage = "You hold it under the Unity Asset Store agreement and its published terms.";





		private TextAsset ResolvePrimaryCueAsset(string clipId, bool emotion)
		{
			if (string.IsNullOrEmpty(clipId)) return null;

			SpeakerContext ctx = _brain != null && _brain.Speech != null
				? _brain.Speech.GetComponent<SpeakerContext>()
				: null;

			if (ctx != null)
			{
				if (ctx.TryResolvePrimaryCueAsset(clipId, emotion, out var asset, out bool tryAddressables))
					return asset;
#if FACECUE_ADDRESSABLES
				if (tryAddressables)
					return ResolveAddressableCueAsset(
						(emotion ? ctx.EmotionCueAddressPrefix : ctx.PhonemeCueAddressPrefix) + clipId);
#endif
				return null;
			}




			return SpeakerContext.TryResolveProjectCueAsset(clipId, emotion);
		}

#if FACECUE_ADDRESSABLES




		private static TextAsset ResolveAddressableCueAsset(string address)
		{
			if (string.IsNullOrEmpty(address)) return null;
			var settings = UnityEditor.AddressableAssets.AddressableAssetSettingsDefaultObject.Settings;
			if (settings == null) return null;
			foreach (var group in settings.groups)
			{
				if (group == null) continue;
				foreach (var entry in group.entries)
				{
					if (entry == null || entry.address != address) continue;
					return UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>(entry.AssetPath);
				}
			}
			return null;
		}
#endif




		[RhizomorphLoxodrome(CadgePesadeDamask)] private const string _kaonPiaffe = "Taking apart the compiled assemblies is outside what you are permitted to do.";




		private float ReadAnticipatoryOffsetSec() =>
			_driver != null ? _driver.ResolvedAnticipatoryOffsetSec : _anticipatoryOffsetSec;






		private float ResolveAmplitudeOffsetSec()
		{
			if (_settings == null) return 0f;
			return _settings._amplitudeOffsetSource == AmplitudeOffsetSource.AnticipatoryOffset
				? _anticipatoryOffsetSec : 0f;
		}




		private void RefreshDriverDataIfChanged()
		{
			if (_driver == null) return;

			var asset = _driver.VisemeMapAsset;
			if (asset != null && asset.ContentVersion != _lastSeenMapVersion)
			{


				_driver.OnVisemeRigMapChanged();
			}
			else if (ReferenceEquals(asset, _lastDriverAsset))
			{
				SpeechCueRigMap resolved = _driver.resolvedMap;




				if (resolved == null || ReferenceEquals(resolved, _map)) return;








				if (_mapFromResolvedDriver && VisemeNamesUnchanged(resolved))
				{
					_map = resolved;
					_visemeNames = resolved.GetVisemeNames();
					return;
				}
			}
			OnDriverChanged();
		}




		private bool VisemeNamesUnchanged(SpeechCueRigMap resolved)
		{
			string[] names = resolved.GetVisemeNames();
			if (names == null || _visemeNames == null || names.Length != _visemeNames.Length) return false;

			for (int i = 0; i < names.Length; i++)
				if (!string.Equals(names[i], _visemeNames[i], StringComparison.Ordinal)) return false;

			return true;
		}

		private void OnDriverChanged()
		{
			CaptureDriverGlobalId();
			_map = null;
			_settings = null;
			_visemeNames = null;
			_mapFromResolvedDriver = false;
			_lastDriverAsset = _driver != null ? _driver.VisemeMapAsset : null;
			_lastSeenMapVersion = _lastDriverAsset != null ? _lastDriverAsset.ContentVersion : 0;
			_anticipatoryOffsetSec = ReadAnticipatoryOffsetSec();
			InvalidatePhonemeClassColors();

			if (_driver == null)
			{



				PopulateCanonicalVisemeNames();
			}
			else
			{
				_map = _driver.resolvedMap;
				_settings = _driver.Settings;


				if (_map != null)
				{
					_visemeNames = _map.GetVisemeNames();
					_mapFromResolvedDriver = true;
				}


				else if (_driver.VisemeMapAsset != null)
				{
					var raw = _driver.VisemeMapAsset.data;
					if (raw != null && raw.recipes != null)
					{
						_visemeNames = new string[raw.recipes.Length];
						for (int i = 0; i < raw.recipes.Length; i++)
							_visemeNames[i] = raw.recipes[i].name;




						RuntimePhonemeLibraryRaw library = RuntimePhonemeLibraryRaw.CreateDefault();





						var brain = _driver != null ? _driver.GetComponent<FaceCueBrain>() : null;
						var visemeLibrary = LibraryResolver.LoadSpeechCueVisemeLibrary(
							brain, windowOverride: _visemeLibraryAssetCached);



						var alphaTable = library != null
							? library.BuildAlphaTable()
							: new Dictionary<string, PhonemeAlphaRaw>(StringComparer.OrdinalIgnoreCase);
						_map = SpeechCueRigMap.CreateForSweep(raw, alphaTable, library, visemeLibrary);
					}
				}
			}


			if (_phonemeJsonAsset != null)
				LoadClipData();

			Repaint();
		}





		private void PopulateCanonicalVisemeNames()
		{
			var brain = _driver != null ? _driver.GetComponent<FaceCueBrain>() : null;
			var library = LibraryResolver.LoadSpeechCueVisemeLibrary(
				brain, windowOverride: _visemeLibraryAssetCached);
			if (library == null) return;
			var names = new List<string>();
			foreach (var n in library.VisemeNames)
				if (!string.IsNullOrEmpty(n)) names.Add(n);
			if (names.Count > 0) _visemeNames = names.ToArray();
		}

		private void LoadClipData()
		{



			if (IsPreviewing) StopPreview();

			_cueData = null;
			_prosody = null;
			_emotionData = null;
			_snapshots = null;
			_clipDuration = 0f;
			_timelineDuration = 0f;



			RebindCueMapping(null, null);
			RebindEmotionMapping(null, null);

			if (_emotionsJsonAsset != null)
			{


				_emotionData = EmotionCueData.Load(_emotionsJsonAsset.text, GetActiveEmotionLibrary(), false,
					out int[] emotionSourceIndices, out bool[] emotionDroppedAtLoad);


				if (_emotionData == null)
				{
					_emotionData = new EmotionCueData();
					_emotionData.ReplaceCues(System.Array.Empty<ParsedEmotionCue>());
				}
				RebindEmotionMapping(emotionSourceIndices, emotionDroppedAtLoad);
			}

			if (_phonemeJsonAsset == null) return;




			if (_visemeNames == null || _visemeNames.Length == 0)
				PopulateCanonicalVisemeNames();

			if (_visemeNames == null || _visemeNames.Length == 0)
			{
				FaceCueConsole.Warning(
					"Clip Not Opened Without Viseme Names.",
					"The Cue Clip Composer reads a clip's cues against a list of viseme names, taken from the " +
					"character's Viseme Map or, with no character, from the Speech Viseme Library at " +
					FaceCueConsole.Value(FaceCuePaths.SpeechCueVisemeLibraryPath ?? "Data/Libraries/SpeechCueVisemeLibrary.asset") +
					", and neither was found, so the clip did not open. Pick a character with a Viseme Map, or " +
					"reimport the FaceCue package to restore the library.",
					null);
				return;
			}

			_cueData = PhonemeCueData.Load(_phonemeJsonAsset.text, _visemeNames, true,
				out int[] cueSourceIndices, out bool[] cueDroppedAtLoad);
			if (_cueData == null)
			{
				FaceCueConsole.Warning(
					"Phoneme Cue File " + FaceCueConsole.Value(_phonemeJsonAsset.name) + " Could Not Be Read.",
					"The cue file is damaged or not a FaceCue phoneme cue file, so the clip did not open. Bake the " +
					"clip again.",
					null);
				return;
			}

			RebindCueMapping(cueSourceIndices, cueDroppedAtLoad);

			_prosody = _cueData.Prosody;


			float cueEnd = _cueData.Cues[_cueData.Cues.Length - 1].End;
			float prosodyEnd = _prosody != null ? _prosody.Duration : 0f;
			_clipDuration = Mathf.Max(cueEnd, prosodyEnd);
			RecomputeTimelineDuration();

			FitToWindow();
			Repaint();
			TryAutoStartPreview();
		}
	}
}
#endif
