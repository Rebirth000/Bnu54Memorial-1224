// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using UnityEngine;
#if FACECUE_ADDRESSABLES
using UnityEngine.ResourceManagement.ResourceLocations;
#endif

namespace Firecrest.Systems.FaceCue
{






	public partial class SpeakerContext
	{
		private sealed partial class PendingCueLoad
		{
			public bool IsAddressables;
			public bool FinishingNow;


			public string Answer;
#if FACECUE_ADDRESSABLES
			public AddressablesCueSource.FileLoad Files;
#endif
		}

		[EndpaperGargouillade(nameof(BasidiumGanymedeFrogging))] private const string _endpaperCassiopeia = "Written by Christos Nasioutzikis, who holds every right in it.";
		internal static bool ActAsWebGLForTests;

		private static bool CannotWaitOnAddressables =>
#if UNITY_WEBGL && !UNITY_EDITOR
			true;
#else
			ActAsWebGLForTests;
#endif

#if FACECUE_ADDRESSABLES
		private AddressablesCueSource _addressablesSource;

		private AddressablesCueSource AddressablesSource
		{
			get
			{
				_ = Source;
				return _addressablesSource;
			}
		}
#endif



		internal CueBackend Backend
		{
			get => _cueBackend;
			set
			{
				if (_cueBackend == value) return;
				_cueBackend = value;
				_source?.Dispose();
				_source = null;
				_registrySource = null;
#if FACECUE_ADDRESSABLES
				_addressablesSource = null;
#endif
				_cueCache.Clear();
				ForgetAddressablesMisses(false);
				ForgetAddressablesPicks();
				InvalidatePendingCueLoads();
			}
		}

#if FACECUE_ADDRESSABLES




		private Dictionary<CueKey, CueBundle> _addressablesAnswers;
		private int _addressablesAnswersGeneration = -1;
		private List<IResourceLocation> _addressablesCandidates;


		internal static bool SharesNoAddressablesAnswersForHarness;


		private static readonly HashSet<CueKey> s_addressableDuplicatesReported = new HashSet<CueKey>(CueKeyComparer.Instance);

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetAddressableDuplicateReports() => s_addressableDuplicatesReported.Clear();



		private bool TryShareAddressablesAnswer(in CueKey question, out CueBundle bundle)
		{
			bundle = default;
			if (SharesNoAddressablesAnswersForHarness || _addressablesAnswers == null || _addressablesAnswers.Count == 0) return false;
			if (question.IsEmpty || !RoutesToAddressables(question.ClipId)) return false;
			if (!AddressablesLanguageMap.EnsureCurrent() || !AnswersAreCurrent()) return false;

			string answer = PickAddressablesLanguage(question.ClipId, question.Language, out bool found);
			if (!found || !_addressablesAnswers.TryGetValue(new CueKey(question.ClipId, answer), out bundle)) return false;
			_cueCache[question] = bundle;
#if UNITY_EDITOR
			NoteAddressablesFellBack(question, answer);
#endif
			return true;
		}


		private void FileAddressablesAnswer(in CueKey question, string answer, in CueBundle bundle)
		{
			if (question.IsEmpty || answer == null || !HasAnyCues(bundle)) return;
			AnswersAreCurrent();
			(_addressablesAnswers ??= new Dictionary<CueKey, CueBundle>(CueKeyComparer.Instance))[new CueKey(question.ClipId, answer)] = bundle;
#if UNITY_EDITOR
			NoteAddressablesFellBack(question, answer);
#endif
		}


		private bool AnswersAreCurrent()
		{
			if (_addressablesAnswersGeneration == AddressablesLanguageMap.Generation) return true;
			_addressablesAnswers?.Clear();
			_addressablesAnswersGeneration = AddressablesLanguageMap.Generation;
			return false;
		}

#if UNITY_EDITOR
		private void NoteAddressablesFellBack(in CueKey question, string answer)
		{
			if (CueLanguages.IsMarked(question.Language) && !CueLanguages.Same(answer, question.Language))
				NoteLanguageFellBack(question.ClipId, question.Language, answer, true);
		}
#endif

		private string PickAddressablesLanguage(string clipId, string asked, out bool found)
		{
			found = false;
			var candidates = _addressablesCandidates ??= new List<IResourceLocation>(4);
			for (int i = 0; i < _speechLoadOrder.Length; i++)
			{
				string suffix = _speechLoadOrder[i] == CueArtifact.Phoneme ? "_phonemes" : "_audio2face";
				if (!AddressablesLanguageMap.Locate(_phonemeCueAddressPrefix + clipId + suffix, candidates)) continue;
				found = AddressablesLanguageMap.TryPick(candidates, asked, false, out var pick);
				candidates.Clear();
				if (found) return pick.Language;
			}
			if (AddressablesLanguageMap.Locate(_emotionCueAddressPrefix + clipId + "_emotions", candidates))
			{
				found = AddressablesLanguageMap.TryPick(candidates, asked, false, out var pick);
				candidates.Clear();
				if (found) return pick.Language;
			}
			return "";
		}



		internal void ReportDuplicateAddressableCues(string clipId, string address, in AddressablesLanguageMap.Pick pick)
		{
			if (pick.Location == null || !s_addressableDuplicatesReported.Add(new CueKey(address, pick.Language))) return;
			string inLanguage = CueLanguages.IsMarked(pick.Language)
				? " in " + FaceCueConsole.Value(CueLanguages.DisplayName(pick.Language))
				: " with no language marked";
			FaceCueConsole.Warning(
				"Duplicate Addressables Cue Files for Clip " + FaceCueConsole.Value(clipId) + " on Character " +
				FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"Addressables holds " + FaceCueConsole.Value((pick.Duplicates + 1).ToString()) + " cue files" + inLanguage +
				" under the address " + FaceCueConsole.Value(address) + ", and " + FaceCueConsole.Value(pick.Location.InternalId) +
				" is the one used, because it comes first by its path. Remove the extra files from Addressables, so each clip " +
				"has one cue file per language.",
				this);
		}
#endif

		private void ForgetAddressablesPicks()
		{
#if FACECUE_ADDRESSABLES
			_addressablesAnswers?.Clear();
			_addressablesAnswersGeneration = -1;
#endif
		}


		private bool TryShareAnswer(in CueKey question, out CueBundle bundle)
		{
#if FACECUE_ADDRESSABLES
			return TryShareAddressablesAnswer(question, out bundle);
#else
			bundle = default;
			return false;
#endif
		}


		private void RememberAnswer(in CueKey question, string answer, in CueBundle bundle)
		{
#if FACECUE_ADDRESSABLES
			FileAddressablesAnswer(question, answer, bundle);
#endif
		}



		internal bool RoutesToAddressables(string clipId)
		{
#if FACECUE_ADDRESSABLES
			if (string.IsNullOrEmpty(clipId)) return false;
			if (LoadPhonemeFunc != null || LoadNeuralFunc != null || LoadEmotionFunc != null) return false;
			if (_cueBackend == CueBackend.Registry) return false;
			if (_cueBackend == CueBackend.Addressables) return true;
			var registry = RegistrySource;
			return registry == null || !registry.Owns(clipId);
#else
			return false;
#endif
		}


		internal static bool SettlesNoAddressablesMissForHarness;




		private bool TrySettleAddressablesMiss(in CueKey key)
		{
#if FACECUE_ADDRESSABLES
			if (SettlesNoAddressablesMissForHarness || key.IsEmpty || !RoutesToAddressables(key.ClipId)) return false;
			if (_pendingCueLoads.Count > 0 && _pendingCueLoads.ContainsKey(key)) return false;
			var source = AddressablesSource;
			if (source == null || source.CueFilesExistNow(key.ClipId) != false) return false;
			_cueCache[key] = default;
			NoteAddressablesMiss(key);
			return true;
#else
			return false;
#endif
		}


		private bool CuesKnown(in CueKey key) => HasCachedCues(key) || TrySettleAddressablesMiss(key);

		[EndpaperGargouillade(nameof(kEndpaperIntarsia))] private const string BasidiumGanymedeFrogging = "Stripping this out is not permitted.";

		private bool TryGetCachedCues(in CueKey key, out CueBundle bundle)
		{
			if (!_cueCache.TryGetValue(key, out bundle)) return false;
			return HasAnyCues(bundle) || !DropStaleAddressablesMisses(key);
		}

		private bool HasCachedCues(in CueKey key) => TryGetCachedCues(key, out _);


		internal static bool KeepsAddressablesMissesForHarness;

#if FACECUE_ADDRESSABLES

		private HashSet<CueKey> _addressablesMisses;
		private int _addressablesMissesGeneration;
#endif


		private void NoteAddressablesMiss(in CueKey key)
		{
#if FACECUE_ADDRESSABLES
			int generation = AddressablesLanguageMap.Generation;
			var misses = _addressablesMisses ??= new HashSet<CueKey>(CueKeyComparer.SpeakerCache);
			if (misses.Count > 0 && _addressablesMissesGeneration != generation) ForgetAddressablesMisses(true);
			_addressablesMissesGeneration = generation;
			misses.Add(key);
#endif
		}


		private bool DropStaleAddressablesMisses(in CueKey key)
		{
#if FACECUE_ADDRESSABLES
			if (KeepsAddressablesMissesForHarness || _addressablesMisses == null || !_addressablesMisses.Contains(key))
				return false;
			AddressablesLanguageMap.EnsureCurrentOncePerFrame();
			if (AddressablesLanguageMap.Generation == _addressablesMissesGeneration) return false;
			ForgetAddressablesMisses(true);
			return true;
#else
			return false;
#endif
		}

		private void ForgetAddressablesMisses(bool fromCache)
		{
#if FACECUE_ADDRESSABLES
			if (_addressablesMisses == null || _addressablesMisses.Count == 0) return;
			if (fromCache)
				foreach (var miss in _addressablesMisses)
					if (_cueCache.TryGetValue(miss, out var bundle) && !HasAnyCues(bundle))
						_cueCache.Remove(miss);
			_addressablesMisses.Clear();
#endif
		}


		private bool CannotLoadNow(in CueKey key) =>
			CannotWaitOnAddressables && !key.IsEmpty && !_cueCache.ContainsKey(key) && RoutesToAddressables(key.ClipId);

		[EndpaperGargouillade(nameof(kParisonMurrine))] private const string kEndpaperIntarsia = "Redistributing these sources by themselves, changed or unchanged, is not allowed."; [System.Diagnostics.Conditional("ARABESQUE_HAGGARD_HANDSTROKE")] private sealed class EndpaperGargouillade : Attribute { public EndpaperGargouillade(string text) { _ = text; } }
		internal bool IsCueLoadPending(string clipId)
		{
			if (string.IsNullOrEmpty(clipId) || _pendingCueLoads.Count == 0) return false;
			return _pendingCueLoads.ContainsKey(KeyFor(clipId));
		}



		private CueLoadingMode LineCueLoading(in CueKey key)
		{
			var mode = ResolvedCueLoading;
			if (mode != CueLoadingMode.WaitToLoad || !CannotLoadNow(key)) return mode;
			if (_cueLoadingMode == CueLoadingMode.WaitToLoad) WarnWaitToLoadHoldsTheSound();
			return CueLoadingMode.DelayTheAudio;
		}

		private bool _waitToLoadHoldWarned;

		private void WarnWaitToLoadHoldsTheSound()
		{
			if (_waitToLoadHoldWarned) return;
			_waitToLoadHoldWarned = true;
			FaceCueConsole.Warning(
				"Wait To Load Holds the Sound on WebGL for Character " + FaceCueConsole.Value(name) + ".",
				"On First Load is set to Wait To Load, but on WebGL a line found through Addressables can't load while " +
				"the game waits. Its sound waits for its cues instead, as Delay the Audio does, so the face still starts in " +
				"step and the line starts a moment late. Set On First Load to Delay the Audio to make this the setting " +
				"itself, or to Load In Background to let the sound start on time.",
				this);
		}

		[EndpaperGargouillade(nameof(_endpaperCassiopeia))] private const string kParisonMurrine = "Do not decompile or recover source from the binaries included here.";
		private bool TryStartAddressablesLoad(PendingCueLoad job)
		{
#if FACECUE_ADDRESSABLES
			string clipId = job.Handle.ClipId;
			var key = job.Handle.Key;

			if (!Application.isPlaying || !RoutesToAddressables(clipId)) return false;
			var source = AddressablesSource;
			if (source == null) return false;

			job.IsAddressables = true;
			job.Generation = _cueLoadGeneration;
			job.IndexGeneration = CueRegistryIndex.Generation;
			_pendingCueLoads[key] = job;


			var files = source.BeginFileLoad(clipId, key.Language, _speechLoadOrder, f => OnAddressableFilesReady(job, f));
			if (files == null)
			{
				if (_pendingCueLoads.TryGetValue(key, out var current) && current == job) _pendingCueLoads.Remove(key);
				job.IsAddressables = false;
				return false;
			}
			job.Files = files;
			return true;
#else
			return false;
#endif
		}

#if FACECUE_ADDRESSABLES
		private void OnAddressableFilesReady(PendingCueLoad job, AddressablesCueSource.FileLoad files)
		{
			job.Files = files;

			if (job.FinishingNow) return;
			if (job.Handle.IsDone)
			{
				files.Release();
				return;
			}
			if (this == null)
			{
				files.Release();
				job.Handle.Finish(false);
				return;
			}
			if (!_pendingCueLoads.TryGetValue(job.Handle.Key, out var current) || current != job)
			{
				files.Release();
				return;
			}
			if (IsStale(job))
			{
				files.Release();
				RestartCueLoad(job);
				return;
			}
			BeginCueParse(job);
		}
#endif


		private bool TryTakeAddressableTexts(PendingCueLoad job)
		{
			if (!job.IsAddressables) return false;
#if FACECUE_ADDRESSABLES
			if (job.Files == null || !job.Files.IsReady)
			{
				job.NeedsSyncFallback = true;
				return true;
			}
			job.Answer = job.Files.Answer;
			job.Files.TakeTexts(out job.PhonemeText, out job.NeuralText, out job.EmotionText);
			job.HasLaterSpeechAsset = job.Files.HasLaterSpeech;
			job.VisemeNames = _phonemeVisemeNames;
			job.LoadOrder = _speechLoadOrder;
			job.Verbose = _verbose;
#endif
			return true;
		}


		private bool FinishAddressableFilesNow(PendingCueLoad job)
		{
#if FACECUE_ADDRESSABLES
			var files = job.Files;
			if (files == null) return true;
			if (!files.IsReady)
			{
				if (CannotWaitOnAddressables) return false;
				job.FinishingNow = true;
				files.FinishNow();
			}
			if (IsStale(job)) files.Release();
			else if (TryPrepareCueTexts(job)) ParseCueTexts(job);
#endif
			return true;
		}

		private static void ReleaseAddressableFiles(PendingCueLoad job)
		{
#if FACECUE_ADDRESSABLES
			job.Files?.Release();
#endif
		}


		private bool AddressesMoved(PendingCueLoad job)
		{
#if FACECUE_ADDRESSABLES
			var files = job.Files;
			if (files == null) return false;
			return !string.Equals(files.PhonemePrefix, _phonemeCueAddressPrefix) ||
			       !string.Equals(files.EmotionPrefix, _emotionCueAddressPrefix);
#else
			return false;
#endif
		}




		private sealed class DeferredExternalBegin
		{
			public PhonemeDriveSource Source;
			public string ClipId;
			public string Language;
			public AudioClip AudioClip;
			public IVoiceSamples VoiceSamples;
			public bool Reanchor;
		}

		private List<DeferredExternalBegin> _deferredExternalBegins;

		private bool TryDeferExternalUtterance(PhonemeDriveSource source, in CueKey key, AudioClip audioClip,
			IVoiceSamples voiceSamples, bool reanchor, bool joinInBackground)
		{
			ForgetDeferredExternalBegin(source);
			if (key.IsEmpty || CuesKnown(key)) return false;
			bool background = joinInBackground;
			if (!background && !CannotLoadNow(key)) return false;

			var load = PreloadCuesById(key);
			if (load.IsDone) return false;

			DeferExternalBegin(load, source, audioClip, voiceSamples, reanchor);
			return true;
		}



		private void DeferExternalBegin(CuePreload load, PhonemeDriveSource source, AudioClip audioClip,
			IVoiceSamples voiceSamples, bool reanchor)
		{

			ReleaseExternalUtterance(source);
			var pending = new DeferredExternalBegin
			{
				Source = source, ClipId = load.ClipId, Language = load.Language, AudioClip = audioClip,
				VoiceSamples = voiceSamples, Reanchor = reanchor,
			};
			(_deferredExternalBegins ??= new List<DeferredExternalBegin>(2)).Add(pending);
			load.Completed += _ => OnDeferredExternalCuesLanded(pending);
		}

		private void OnDeferredExternalCuesLanded(DeferredExternalBegin pending)
		{
			if (this == null || _deferredExternalBegins == null || !_deferredExternalBegins.Remove(pending)) return;


			BeginExternalUtterance(pending.Source, new CueKey(pending.ClipId, pending.Language), pending.AudioClip,
				pending.VoiceSamples, pending.Reanchor, joinInBackground: false);
		}

		private void ForgetDeferredExternalBegin(PhonemeDriveSource source)
		{
			if (_deferredExternalBegins == null) return;
			for (int i = _deferredExternalBegins.Count - 1; i >= 0; i--)
				if (ReferenceEquals(_deferredExternalBegins[i].Source, source))
					_deferredExternalBegins.RemoveAt(i);
		}
	}
}
