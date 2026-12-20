// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if FACECUE_ADDRESSABLES
using System;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace Firecrest.Systems.FaceCue
{








	internal sealed class AddressablesCueSource : ICueSource
	{
		private readonly SpeakerContext _owner;




		private readonly List<AsyncOperationHandle> _retainedHandles = new List<AsyncOperationHandle>();

#if FACECUE_PROFILERMARKERS
		private static readonly ProfilerMarker s_MarkerPhonemeLoad =
			new ProfilerMarker("PhonemeCue.Speaker.PhonemeLoad");
		private static readonly ProfilerMarker s_MarkerPhonemeParse =
			new ProfilerMarker("PhonemeCue.Speaker.PhonemeParse");
		private static readonly ProfilerMarker s_MarkerNeuralLoad =
			new ProfilerMarker("PhonemeCue.Speaker.NeuralLoad");
		private static readonly ProfilerMarker s_MarkerNeuralParse =
			new ProfilerMarker("PhonemeCue.Speaker.NeuralParse");
		private static readonly ProfilerMarker s_MarkerEmotionLoad =
			new ProfilerMarker("PhonemeCue.Speaker.EmotionLoad");
		private static readonly ProfilerMarker s_MarkerEmotionParse =
			new ProfilerMarker("PhonemeCue.Speaker.EmotionParse");
#endif


		internal static bool EmotionRanksAloneForHarness;


		private string _speechPickClip;
		private string _speechPickLanguage;


		private string _answerClip;
		private string _answerLanguage;

		private readonly List<IResourceLocation> _candidates = new List<IResourceLocation>(4);


		private string _addressClip;
		private string _addressPhonemePrefix;
		private string _addressEmotionPrefix;
		private string _phonemeAddress;
		private string _neuralAddress;
		private string _emotionAddress;

		public AddressablesCueSource(SpeakerContext owner)
		{
			_owner = owner;
		}

		private void BuildAddresses(string clipId)
		{
			string phonemePrefix = _owner.PhonemeCueAddressPrefix;
			string emotionPrefix = _owner.EmotionCueAddressPrefix;
			if (_addressClip != null && string.Equals(_addressClip, clipId) &&
			    string.Equals(_addressPhonemePrefix, phonemePrefix) && string.Equals(_addressEmotionPrefix, emotionPrefix))
				return;
			_addressClip = clipId;
			_addressPhonemePrefix = phonemePrefix;
			_addressEmotionPrefix = emotionPrefix;
			_phonemeAddress = phonemePrefix + clipId + AddressablesLanguageMap.PhonemeSuffix;
			_neuralAddress = phonemePrefix + clipId + AddressablesLanguageMap.NeuralSuffix;
			_emotionAddress = emotionPrefix + clipId + AddressablesLanguageMap.EmotionSuffix;
		}










		internal bool? CueFilesExistNow(string clipId)
		{
			if (string.IsNullOrEmpty(clipId) || !CatalogsAnswerNow()) return null;
			string phonemePrefix = _owner.PhonemeCueAddressPrefix;
			string emotionPrefix = _owner.EmotionCueAddressPrefix;
			if (AddressablesLanguageMap.HoldsCueFile(phonemePrefix, clipId, AddressablesLanguageMap.PhonemeSuffix) ||
			    AddressablesLanguageMap.HoldsCueFile(phonemePrefix, clipId, AddressablesLanguageMap.NeuralSuffix) ||
			    AddressablesLanguageMap.HoldsCueFile(emotionPrefix, clipId, AddressablesLanguageMap.EmotionSuffix))
				return true;
			if (!AddressablesLanguageMap.AsksByAddress && !AddressablesLanguageMap.LocatesBracketKeys(phonemePrefix, clipId) &&
			    !AddressablesLanguageMap.LocatesBracketKeys(emotionPrefix, null))
				return false;
			BuildAddresses(clipId);
			return AddressablesLanguageMap.Holds(_phonemeAddress) || AddressablesLanguageMap.Holds(_neuralAddress) ||
			       AddressablesLanguageMap.Holds(_emotionAddress);
		}

		public PhonemeCueData TryLoadPhoneme(string clipId, string language)
		{
#if FACECUE_PROFILERMARKERS
			using var _marker = s_MarkerPhonemeLoad.Auto();
#endif

			string address = _owner.PhonemeCueAddressPrefix + clipId + "_phonemes";
			if (!TryLocateFile(clipId, address, language, false, out var location)) return null;

			try
			{
				var handle = Load(address, location);
				var textAsset = handle.WaitForCompletion();

				if (textAsset == null)
				{
					Addressables.Release(handle);
					return null;
				}

				PhonemeCueData data;
#if FACECUE_PROFILERMARKERS
				using (s_MarkerPhonemeParse.Auto())
#endif
					data = PhonemeCueData.Load(textAsset.text, _owner.PhonemeVisemeNames, _owner.VerboseLogging);
				ReleaseOrRetain(handle);
				return data;
			}
			catch (Exception e)
			{
				if (_owner.VerboseLogging)
					Debug.Log("[SpeakerContext] No phoneme cue file at '" + address + "': " + e.Message, _owner);
				return null;
			}
		}

		public NeuralAnimationData TryLoadNeural(string clipId, string language)
		{
#if FACECUE_PROFILERMARKERS
			using var _marker = s_MarkerNeuralLoad.Auto();
#endif

			string address = _owner.PhonemeCueAddressPrefix + clipId + "_audio2face";
			if (!TryLocateFile(clipId, address, language, false, out var location)) return null;

			try
			{
				var handle = Load(address, location);
				var textAsset = handle.WaitForCompletion();

				if (textAsset == null)
				{
					Addressables.Release(handle);
					return null;
				}

				NeuralAnimationData data;
#if FACECUE_PROFILERMARKERS
				using (s_MarkerNeuralParse.Auto())
#endif
					data = NeuralAnimationData.Load(textAsset.text, _owner.VerboseLogging);
				ReleaseOrRetain(handle);
				return data;
			}
			catch (Exception e)
			{
				if (_owner.VerboseLogging)
					Debug.Log("[SpeakerContext] No neural data at '" + address + "': " + e.Message, _owner);
				return null;
			}
		}

		public EmotionCueData TryLoadEmotion(string clipId, string language)
		{
#if FACECUE_PROFILERMARKERS
			using var _marker = s_MarkerEmotionLoad.Auto();
#endif

			string address = _owner.EmotionCueAddressPrefix + clipId + "_emotions";
			if (!TryLocateFile(clipId, address, language, true, out var location)) return null;

			try
			{
				var handle = Load(address, location);
				var textAsset = handle.WaitForCompletion();

				if (textAsset == null)
				{
					Addressables.Release(handle);
					return null;
				}

				EmotionCueData data;
#if FACECUE_PROFILERMARKERS
				using (s_MarkerEmotionParse.Auto())
#endif
					data = EmotionCueData.Load(textAsset.text, _owner.VerboseLogging);
				ReleaseOrRetain(handle);
				return data;
			}
			catch (Exception e)
			{
				if (_owner.VerboseLogging)
					Debug.Log("[SpeakerContext] No emotion cue file at '" + address + "': " + e.Message, _owner);
				return null;
			}
		}




		private bool TryLocateFile(string clipId, string address, string language, bool emotion, out IResourceLocation location)
		{
			location = null;
			bool follows = emotion && _speechPickClip == clipId && !EmotionRanksAloneForHarness;
			string asked = follows ? _speechPickLanguage : language;
			if (emotion) _speechPickClip = null;

			if (!AddressablesKeyExists(address)) return false;
			if (!AddressablesLanguageMap.EnsureCurrent() || !AddressablesLanguageMap.Locate(address, _candidates))
				return true;

			bool picked = AddressablesLanguageMap.TryPick(_candidates, asked, follows, out var pick);
			_candidates.Clear();
			if (!picked) return false;

			location = pick.Location;
			if (!emotion)
			{
				_speechPickClip = clipId;
				_speechPickLanguage = pick.Language;
			}

			if (!emotion || !follows)
			{
				_answerClip = clipId;
				_answerLanguage = pick.Language;
			}
			if (pick.Duplicates > 0) _owner.ReportDuplicateAddressableCues(clipId, address, pick);
			return true;
		}







		internal bool TryTakeAnswer(string clipId, out string answer)
		{
			answer = _answerLanguage;
			bool mine = _answerClip != null && _answerClip == clipId;
			_answerClip = null;
			_answerLanguage = null;
			return mine;
		}

		private static AsyncOperationHandle<TextAsset> Load(string address, IResourceLocation location) =>
			location != null ? Addressables.LoadAssetAsync<TextAsset>(location) : Addressables.LoadAssetAsync<TextAsset>(address);

		public void Reset() => ReleaseRetainedHandles();

		public void Dispose() => ReleaseRetainedHandles();












		internal FileLoad BeginFileLoad(string clipId, string language, SpeakerContext.CueArtifact[] speechOrder,
			Action<FileLoad> onReady)
		{
			if (!ContentIsBuilt) return null;
			BuildAddresses(clipId);
			var load = new FileLoad(this, clipId, language, _addressPhonemePrefix, _addressEmotionPrefix, _phonemeAddress,
				_neuralAddress, _emotionAddress, speechOrder, onReady);
			load.Start();
			return load;
		}





		internal sealed class FileLoad
		{
			private readonly AddressablesCueSource _source;
			private readonly string _clipId;
			private readonly string _language;
			private readonly string _phonemePrefix;
			private readonly string _emotionPrefix;
			private readonly string _phonemeAddress;
			private readonly string _neuralAddress;
			private readonly string _emotionAddress;
			private readonly SpeakerContext.CueArtifact[] _order;
			private readonly Action<FileLoad> _onReady;

			private AsyncOperationHandle<IList<IResourceLocation>> _lookup;
			private AsyncOperationHandle<TextAsset> _speech;
			private AsyncOperationHandle<TextAsset> _emotion;
			private SpeakerContext.CueArtifact _speechArtifact;
			private bool _lookedUp;
			private bool _starting;
			private bool _released;

			internal FileLoad(AddressablesCueSource source, string clipId, string language, string phonemePrefix,
				string emotionPrefix, string phonemeAddress, string neuralAddress, string emotionAddress,
				SpeakerContext.CueArtifact[] order, Action<FileLoad> onReady)
			{
				_source = source;
				_clipId = clipId;
				_language = language ?? "";
				_phonemePrefix = phonemePrefix;
				_emotionPrefix = emotionPrefix;
				_phonemeAddress = phonemeAddress;
				_neuralAddress = neuralAddress;
				_emotionAddress = emotionAddress;
				_order = order;
				_onReady = onReady;
			}

			internal bool IsReady { get; private set; }


			internal string Answer { get; private set; }


			internal bool HasLaterSpeech { get; private set; }


			internal string PhonemePrefix => _phonemePrefix;
			internal string EmotionPrefix => _emotionPrefix;

			internal void Start()
			{

				System.Collections.IEnumerable keys = new List<object>(3) { _phonemeAddress, _neuralAddress, _emotionAddress };
				_lookup = Addressables.LoadResourceLocationsAsync(keys, Addressables.MergeMode.Union, typeof(TextAsset));
				_lookup.Completed += _ => OnLookedUp();
			}

			private void OnLookedUp()
			{
				if (_lookedUp || _released) return;
				_lookedUp = true;


				var phonemes = new List<IResourceLocation>(2);
				var neurals = new List<IResourceLocation>(2);
				var emotions = new List<IResourceLocation>(2);
				if (_lookup.Status == AsyncOperationStatus.Succeeded && _lookup.Result != null)
				{
					var found = _lookup.Result;
					for (int i = 0; i < found.Count; i++)
					{
						string key = found[i].PrimaryKey;
						if (key == _phonemeAddress) phonemes.Add(found[i]);
						else if (key == _neuralAddress) neurals.Add(found[i]);
						else if (key == _emotionAddress) emotions.Add(found[i]);
					}
				}
				Addressables.Release(_lookup);
				_lookup = default;


				AddressablesLanguageMap.EnsureCurrent();

				IResourceLocation speech = null;
				string speechLanguage = null;
				for (int i = 0; i < _order.Length; i++)
				{
					bool isPhoneme = _order[i] == SpeakerContext.CueArtifact.Phoneme;
					var files = isPhoneme ? phonemes : neurals;
					if (files.Count == 0) continue;
					if (speech != null)
					{
						HasLaterSpeech = true;
						break;
					}
					if (!AddressablesLanguageMap.TryPick(files, _language, false, out var pick)) continue;
					speech = pick.Location;
					speechLanguage = pick.Language;
					_speechArtifact = _order[i];
					if (pick.Duplicates > 0)
						_source._owner.ReportDuplicateAddressableCues(_clipId, isPhoneme ? _phonemeAddress : _neuralAddress, pick);
				}

				IResourceLocation emotion = null;
				bool follows = speechLanguage != null && !EmotionRanksAloneForHarness;
				if (AddressablesLanguageMap.TryPick(emotions, follows ? speechLanguage : _language, follows, out var emotionPick))
				{
					emotion = emotionPick.Location;
					if (emotionPick.Duplicates > 0) _source._owner.ReportDuplicateAddressableCues(_clipId, _emotionAddress, emotionPick);
				}
				Answer = speechLanguage ?? (emotion != null ? emotionPick.Language : null);


				_starting = true;
				if (speech != null)
				{
					_speech = Addressables.LoadAssetAsync<TextAsset>(speech);
					_speech.Completed += _ => CheckReady();
				}
				if (emotion != null)
				{
					_emotion = Addressables.LoadAssetAsync<TextAsset>(emotion);
					_emotion.Completed += _ => CheckReady();
				}
				_starting = false;
				CheckReady();
			}

			private void CheckReady()
			{
				if (IsReady || _released || _starting || !_lookedUp) return;
				if (_speech.IsValid() && !_speech.IsDone) return;
				if (_emotion.IsValid() && !_emotion.IsDone) return;
				IsReady = true;
				_onReady(this);
			}


			internal void FinishNow()
			{
				if (IsReady || _released) return;
				if (!_lookedUp && _lookup.IsValid())
				{
					_lookup.WaitForCompletion();
					OnLookedUp();
				}
				if (_speech.IsValid()) _speech.WaitForCompletion();
				if (_emotion.IsValid()) _emotion.WaitForCompletion();
				CheckReady();
			}


			internal void TakeTexts(out string phonemeText, out string neuralText, out string emotionText)
			{
				string speech = ReadText(_speech);
				emotionText = ReadText(_emotion);
				phonemeText = _speechArtifact == SpeakerContext.CueArtifact.Phoneme ? speech : null;
				neuralText = _speechArtifact == SpeakerContext.CueArtifact.Neural ? speech : null;

				LetGo(ref _speech);
				LetGo(ref _emotion);
				_released = true;
			}


			internal void Release()
			{
				if (_released) return;
				_released = true;
				if (_lookup.IsValid()) Addressables.Release(_lookup);
				if (_speech.IsValid()) Addressables.Release(_speech);
				if (_emotion.IsValid()) Addressables.Release(_emotion);
				_lookup = default;
				_speech = default;
				_emotion = default;
			}

			private static string ReadText(AsyncOperationHandle<TextAsset> handle)
			{
				if (!handle.IsValid() || handle.Status != AsyncOperationStatus.Succeeded || handle.Result == null) return null;
				return handle.Result.text;
			}

			private void LetGo(ref AsyncOperationHandle<TextAsset> handle)
			{
				if (!handle.IsValid()) return;
				if (handle.Status == AsyncOperationStatus.Succeeded) _source.ReleaseOrRetain(handle);
				else Addressables.Release(handle);
				handle = default;
			}
		}




		private static bool AddressablesKeyExists(string key)
		{
			bool? now = KeyExistsNow(key);
			if (now.HasValue) return now.Value;
#if UNITY_WEBGL && !UNITY_EDITOR

			return false;
#else
			if (!AddressablesContentIsBuilt()) return false;

			try
			{
				var locHandle = Addressables.LoadResourceLocationsAsync(key, typeof(TextAsset));
				var locations = locHandle.WaitForCompletion();
				bool exists = locations != null && locations.Count > 0;
				Addressables.Release(locHandle);
				return exists;
			}
			catch (Exception)
			{




				_initFailed = true;
				return false;
			}
#endif
		}



		internal static bool? KeyExistsNow(string key)
		{
			if (string.IsNullOrEmpty(key) || !CatalogsAnswerNow()) return null;
			return AddressablesLanguageMap.Holds(key);
		}




		private static bool CatalogsAnswerNow()
		{
			if (_initFailed || !AddressablesContentIsBuilt()) return false;
			AddressablesLanguageMap.EnsureCurrent();
			bool answers = AnswersWhileStartingForHarness
				? AddressablesLanguageMap.HasLocators
				: AddressablesLanguageMap.ContentCatalogIn;
			if (answers) return true;
			if (!AddressablesLanguageMap.HasLocators && !_startRequested)
			{
				_startRequested = true;
				Addressables.InitializeAsync(true);
			}
			return false;
		}


		internal static bool AnswersWhileStartingForHarness;


		private static bool _startRequested;


		private static bool _initFailed;

#if UNITY_EDITOR

		private static bool? _contentBuilt;
#endif


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForSession()
		{
			_initFailed = false;
#if UNITY_EDITOR
			_contentBuilt = null;
#endif
			_startRequested = false;
		}





		internal static bool ContentIsBuilt => AddressablesContentIsBuilt() && !_initFailed;









		private static bool AddressablesContentIsBuilt()
		{
#if UNITY_EDITOR
			if (_contentBuilt.HasValue) return _contentBuilt.Value;

			bool built;
			try
			{

				string id = PlayerPrefs.GetString(Addressables.kAddressablesRuntimeDataPath,
					Addressables.RuntimePath + "/settings.json");
				built = id.StartsWith("GUID:", StringComparison.Ordinal) ||
				        System.IO.File.Exists(Addressables.ResolveInternalId(id));
			}
			catch
			{
				built = false;
			}

			_contentBuilt = built;
			return built;
#else
			return true;
#endif
		}



		private void ReleaseOrRetain(AsyncOperationHandle handle)
		{
			if (_owner.RetainBundleAfterFirstLoad)
				_retainedHandles.Add(handle);
			else
				Addressables.Release(handle);
		}



		private void ReleaseRetainedHandles()
		{
			for (int i = 0; i < _retainedHandles.Count; i++)
				if (_retainedHandles[i].IsValid())
					Addressables.Release(_retainedHandles[i]);
			_retainedHandles.Clear();
		}
	}
}
#endif
