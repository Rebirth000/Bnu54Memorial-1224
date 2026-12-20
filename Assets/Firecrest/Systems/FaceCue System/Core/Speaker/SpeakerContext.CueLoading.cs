// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{



	internal static class KeptCueFiles
	{
		internal static int Imports { get; private set; }

		internal static void NoteImport() => Imports++;


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForPlaySession() => Imports = 0;
	}




















	public partial class SpeakerContext
	{





		internal enum CueLoadingMode
		{


			WaitToLoad = 0,


			LoadInBackground = 1,




			Auto = 2,



			DelayTheAudio = 3
		}




		internal enum AudioDelayMethod
		{

			Pause = 0,



			SilentRestart = 1
		}

		[Tooltip("How a line's cues load when it plays, if they have not loaded yet: a Cue Registry's streamable group, or " +
		         "the line's files through Addressables.\n\n" +
		         "Loading is quick, too quick to notice on most devices, but on very low-end or older mobile " +
		         "devices, or a busy one, or when the files come from a server, it can show as a stall on that line's first " +
		         "frame. This setting chooses what gives way while it loads.\n\n" +
		         "Wait To Load: the cues load on the line's first frame, and the sound waits with it, so the face is in " +
		         "step from the start\n" +
		         "Delay the Audio: the cues load without holding up a frame, and the line's sound waits for them, so the " +
		         "face is in step from the start and the line starts a moment late\n" +
		         "Load In Background: the cues load without holding up a frame, and the face joins the line a moment " +
		         "later, picking it up at the right point and fully in step from there\n" +
		         "Auto: Wait To Load in the editor, Load In Background in a player\n\n" +
		         "A group or line loaded ahead of time from a script starts with its cues in place, whatever this is set to.\n\n" +
		         "A line played through the Voice Source follows this too, except that under Delay the Audio its sound " +
		         "only waits when the voice source starts the sound itself. Otherwise the face joins a moment later.")]
		[SerializeField] private CueLoadingMode _cueLoadingMode = CueLoadingMode.Auto;

		[Tooltip("How Delay the Audio holds a line's sound while its group loads.\n\n" +
		         "Pause: the Audio Source reports that it is not playing until the sound starts\n" +
		         "Silent Restart: the Audio Source reports that it is playing throughout")]

		[SerializeField] private AudioDelayMethod _audioDelayMethod = AudioDelayMethod.SilentRestart;

		internal CueLoadingMode CueLoading
		{
			get => _cueLoadingMode;
			set => _cueLoadingMode = value;
		}

		internal AudioDelayMethod AudioDelay
		{
			get => _audioDelayMethod;
			set => _audioDelayMethod = value;
		}




		internal static bool ActAsPlayerForTests;

		internal static bool PlayerCueLoading => ActAsPlayerForTests || !Application.isEditor;

		private CueLoadingMode ResolvedCueLoading =>
			_cueLoadingMode == CueLoadingMode.Auto && !PlayerCueLoading ? CueLoadingMode.WaitToLoad : _cueLoadingMode;


		internal SpeechDriver LineStartSpeech { get; set; }

		private sealed partial class PendingCueLoad
		{
			public SpeakerContext Owner;
			public CuePreload Handle;
			public int Generation;
			public int IndexGeneration;
			public int Restarts;
			public string GroupKey;
			public ResourceRequest GroupRequest;
			public RegistryGroup Group;

			[FolioTanninArabesque(nameof(_haggardGunwaleRhizomorph))] private const string _gluonVolte = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("ARABESQUE_PILEUS_MIZZEN")] private sealed class FolioTanninArabesque : Attribute { public FolioTanninArabesque(string text) { _ = text; } }
			public string PhonemeText;
			public string NeuralText;
			public string EmotionText;
			public bool HasLaterSpeechAsset;
			public string[] VisemeNames;
			public CueArtifact[] LoadOrder;
			public bool Verbose;

			[FolioTanninArabesque(nameof(_gluonVolte))] private const string _haggardGunwaleRhizomorph = "Training a model on these sources needs the author's agreement first.";
			public Task ParseTask;
			public PhonemeCueData Phoneme;
			public NeuralAnimationData Neural;
			public EmotionCueData Emotion;
			public bool NeedsSyncFallback;
			public Exception Error;
		}

		private const int MaxCueLoadRestarts = 3;


		private readonly Dictionary<CueKey, PendingCueLoad> _pendingCueLoads =
			new Dictionary<CueKey, PendingCueLoad>(CueKeyComparer.SpeakerCache);

		private int _cueLoadGeneration;
		private RegistryCueSource _registrySource;

		private static SynchronizationContext s_mainContext;
		private static readonly SendOrPostCallback s_onCueTextsParsed = OnCueTextsParsedPosted;


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetCueLoadingForSession()
		{
			s_mainContext = null;
			StaleLeadInCount = 0;
			LastLoadBeforeAudioFrame = -1;
		}

		private RegistryCueSource RegistrySource
		{
			get
			{
				_ = Source;
				return _registrySource;
			}
		}


		private ClipIdOverrides _clipIdOverrides;

		/// <summary>
		/// Makes this character find a clip's cues under <paramref name="clipId"/> instead of the clip's own name. For an
		/// integration whose voice clips reach the game under other names than the ones their cues were baked under.
		/// </summary>
		/// <param name="clip">The clip to give the clip ID to. Null, or a destroyed clip, is ignored.</param>
		/// <param name="clipId">The clip ID to find the clip's cues under, the name its cue files were baked under. Null
		/// or empty releases the override, the same as <see cref="ReleaseClipIdOverride"/>.</param>
		/// <remarks>
		/// <para>
		/// FaceCue finds a line's cues by the name of the audio clip it plays. Some dialogue tools hand the game a copy of
		/// each voice clip under a name of their own, such as the line's number, so the clip's name no longer matches its
		/// cues. The code that loads or plays the clip knows which line it is, and gives the clip its clip ID here.
		/// </para>
		/// <para>
		/// The override holds wherever this character meets the clip: a line played on its Audio Source, a Timeline clip
		/// playing it, and <see cref="PreloadCues(AudioClip, string)"/> or <see cref="PreloadCuesAsync(AudioClip, string)"/>.
		/// It wins over an override set for every character with <see cref="FaceCueAudio.SetClipIdOverride"/>, and the
		/// clip's own name is used only when neither is set. The line still plays its cues in the current
		/// <see cref="FaceCueProjectSettings.VoiceLanguage"/>, as any line does.
		/// </para>
		/// <para>
		/// Set it before the clip plays or is preloaded. A line already playing keeps the cues it started with, and the
		/// clip's next line uses the new clip ID. Calling it again replaces the clip ID. The override lasts until it is
		/// released or the character is destroyed, and it never keeps the clip loaded. Call it from the main thread.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// IEnumerator SayLine(SpeakerContext speaker, AudioSource source, AudioClip line, string lineClipId)
		/// {
		///     speaker.SetClipIdOverride(line, lineClipId);
		///     yield return speaker.PreloadCuesAsync(line);
		///     source.clip = line;
		///     source.Play();
		/// }
		/// </code>
		/// </example>
		/// <seealso cref="ReleaseClipIdOverride"/>
		/// <seealso cref="FaceCueAudio.SetClipIdOverride"/>
		public void SetClipIdOverride(AudioClip clip, string clipId)
		{
			if (string.IsNullOrEmpty(clipId))
			{
				ReleaseClipIdOverride(clip);
				return;
			}
			if (clip == null) return;
			_clipIdOverrides ??= new ClipIdOverrides();
			_clipIdOverrides.Set(clip, clipId);
		}

		/// <summary>
		/// Gives a clip back its ordinary lookup on this character, ending an override set with
		/// <see cref="SetClipIdOverride"/>.
		/// </summary>
		/// <param name="clip">The clip whose override ends. Null, a destroyed clip, or a clip with no override on this
		/// character is ignored.</param>
		/// <remarks>
		/// The character then finds the clip's cues under the override set for every character with
		/// <see cref="FaceCueAudio.SetClipIdOverride"/> when there is one, and under the clip's own name otherwise. A line
		/// already playing keeps its cues. Call it from the main thread.
		/// </remarks>
		/// <seealso cref="SetClipIdOverride"/>
		public void ReleaseClipIdOverride(AudioClip clip) => _clipIdOverrides?.Release(clip);

		/// <summary>
		/// Loads a line's cues for this character now, so the line does not load them when it starts.
		/// </summary>
		/// <param name="clip">The line's audio clip. Its cues are found the same way the line finds them when it plays:
		/// under the clip ID an override gives the clip (<see cref="SetClipIdOverride"/>), or else by the clip's
		/// name.</param>
		/// <param name="language">The language to load the line's cues in, such as <c>"fr"</c>, when its registry
		/// holds it in several. Null loads them in the current <see cref="FaceCueProjectSettings.VoiceLanguage"/>, as
		/// the line itself would.</param>
		/// <returns>True when the clip has cues of any kind for this character.</returns>
		/// <remarks>
		/// The whole load happens in this call, on the main thread, so it suits a loading screen or any moment
		/// the frame time does not matter. During play, <see cref="PreloadCuesAsync(AudioClip, string)"/> loads the
		/// same cues without holding up the frame. The character has to be set up first, so call it from its
		/// <c>Start</c> onward, not from <c>Awake</c>. A line whose cues are already loaded starts with them in place, whatever
		/// the character's On First Load setting. Loading one line of a streamable group loads the whole group,
		/// so its other lines start quickly too. To load a group by name, use
		/// <see cref="FaceCueRegistry.PreloadGroup(string)"/>. On WebGL a line found through Addressables can't load
		/// while the game waits, so for those lines this call starts the load in the background and returns false.
		/// <para>
		/// A language is a preference, the same way the Voice Language is: a line with no cues in it loads the
		/// cues it does have. Cues loaded in one language are kept apart from another's, so a line plays the
		/// preloaded cues only once it is played in that language, for example after a switch of
		/// <see cref="FaceCueProjectSettings.VoiceLanguage"/> behind a loading screen.
		/// </para>
		/// </remarks>
		/// <seealso cref="PreloadCuesAsync(AudioClip, string)"/>
		public bool PreloadCues(AudioClip clip, string language = null) =>
			HasAnyCues(ResolveCueBundle(KeyFor(ResolveClipId(clip), language)));

		/// <summary>
		/// Loads a line's cues for this character now, by clip ID.
		/// </summary>
		/// <param name="clipId">The clip ID, the name the line's cue files were baked under.</param>
		/// <param name="language">The language to load the line's cues in. Null loads them in the current
		/// <see cref="FaceCueProjectSettings.VoiceLanguage"/>.</param>
		/// <returns>True when the clip has cues of any kind for this character.</returns>
		/// <remarks>The same load as <see cref="PreloadCues(AudioClip, string)"/>.</remarks>
		public bool PreloadCues(string clipId, string language = null) => HasAnyCues(ResolveCueBundle(KeyFor(clipId, language)));

		/// <summary>
		/// Finds a line's cues for this character by clip ID, ready to play through
		/// <see cref="PlayPhonemes"/> on a clock of your own.
		/// </summary>
		/// <param name="clipId">The clip ID, the name the line's cue files were baked under.</param>
		/// <param name="phonemes">The line's phoneme cues, or null when it has none.</param>
		/// <param name="emotions">The line's emotion cues, or null when it has none.</param>
		/// <param name="language">The language to find the line's cues in, such as <c>"fr"</c>, when its registry
		/// holds it in several. Null finds them in the current <see cref="FaceCueProjectSettings.VoiceLanguage"/>, as
		/// a playing line would.</param>
		/// <returns>True when the line has phoneme cues, emotion cues or both. One of the two can still be null when
		/// this returns true, since a line can carry emotion cues and no phoneme cues, or the reverse.</returns>
		/// <remarks>
		/// <para>
		/// For a voice that plays without an audio clip FaceCue can watch, such as one played through FMOD. Find
		/// the line's cues here by the name your audio system uses, then play them with
		/// <see cref="PlayPhonemes"/> and an <see cref="IAudioTimeSource"/> that reads the voice's own position.
		/// When your audio system knows which language the line is playing in, pass it, so the cues match the
		/// recording.
		/// </para>
		/// <para>
		/// The cues are found the same way a playing line finds them, through the character's Cue Backend, and
		/// loaded in this call on the main thread if they are not loaded already. As with
		/// <see cref="PreloadCues(string, string)"/>, the character has to be set up first, so call it from its
		/// <c>Start</c> onward. On WebGL a line found through Addressables can't load while the game waits, so for
		/// those lines this call starts the load in the background and returns false. Wait on
		/// <see cref="PreloadCuesAsync(string, string)"/> first, then call this. A language is a preference: a line
		/// with no cues in it returns the cues it does have.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// if (speaker.TryGetCues(lineKey, out PhonemeCueData phonemes, out EmotionCueData emotions))
		///     line = speaker.PlayPhonemes(phonemes, emotions, voiceClock);
		/// </code>
		/// </example>
		/// <seealso cref="FaceCueBrain.TryGetCues"/>
		public bool TryGetCues(string clipId, out PhonemeCueData phonemes, out EmotionCueData emotions,
			string language = null)
		{
			CueBundle bundle = ResolveCueBundle(KeyFor(clipId, language));
			phonemes = bundle.Phoneme;
			emotions = bundle.Emotion;
			return phonemes != null || emotions != null;
		}

		/// <summary>
		/// Starts loading a line's cues for this character in the background, so neither the line nor this call
		/// holds up a frame.
		/// </summary>
		/// <param name="clip">The line's audio clip. Its cues are found the same way the line finds them when it plays:
		/// under the clip ID an override gives the clip (<see cref="SetClipIdOverride"/>), or else by the clip's
		/// name.</param>
		/// <param name="language">The language to load the line's cues in, such as <c>"fr"</c>, when its registry
		/// holds it in several. Null loads them in the current <see cref="FaceCueProjectSettings.VoiceLanguage"/>, as
		/// the line itself would.</param>
		/// <returns>A request to wait on, never null. It has already finished when the clip is null or its cues
		/// are already loaded.</returns>
		/// <remarks>
		/// The request works like Unity's own load requests: yield it from a coroutine, check
		/// <see cref="CuePreload.IsDone"/>, subscribe to <see cref="CuePreload.Completed"/>, or, on Unity 2023.1
		/// and later, <c>await</c> it. Asking again for a clip that is still loading in the same language returns
		/// the same request. A
		/// line that starts before the request has finished carries on from where it got to, then follows the
		/// character's On First Load setting, so starting the line early is never worse than not preloading. Lines
		/// held in a Cue Registry load in the background, along with their
		/// whole streamable group, so the group's other lines start quickly too. Lines found through Addressables load
		/// in the background as well. Lines found through a loader of your own load in this call, as
		/// <see cref="PreloadCues(AudioClip, string)"/> does. To load a group by
		/// name, use <see cref="FaceCueRegistry.PreloadGroupAsync(string)"/>. Call it from the main thread, and from
		/// the character's <c>Start</c> onward, not from <c>Awake</c>, since the character has to be set up first.
		/// <para>
		/// A language is a preference, the same way the Voice Language is. Cues loaded in one language are kept
		/// apart from another's, so a line plays the preloaded cues only once it is played in that language. That
		/// lets a loading screen load the next language's lines before the game switches
		/// <see cref="FaceCueProjectSettings.VoiceLanguage"/> to it.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// IEnumerator SayLine(SpeakerContext speaker, AudioSource source, AudioClip line)
		/// {
		///     yield return speaker.PreloadCuesAsync(line);
		///     source.clip = line;
		///     source.Play();
		/// }
		/// </code>
		/// </example>
		/// <seealso cref="PreloadCues(AudioClip, string)"/>
		public CuePreload PreloadCuesAsync(AudioClip clip, string language = null) =>
			PreloadCuesById(KeyFor(ResolveClipId(clip), language));

		/// <summary>
		/// Starts loading a line's cues for this character in the background, by clip ID.
		/// </summary>
		/// <param name="clipId">The clip ID, the name the line's cue files were baked under.</param>
		/// <param name="language">The language to load the line's cues in. Null loads them in the current
		/// <see cref="FaceCueProjectSettings.VoiceLanguage"/>.</param>
		/// <returns>A request to wait on, never null.</returns>
		/// <remarks>The same load as <see cref="PreloadCuesAsync(AudioClip, string)"/>.</remarks>
		public CuePreload PreloadCuesAsync(string clipId, string language = null) => PreloadCuesById(KeyFor(clipId, language));

		private CuePreload PreloadCuesById(in CueKey key)
		{
			if (!key.IsEmpty && _pendingCueLoads.TryGetValue(key, out var pending))
				return pending.Handle;

			var handle = new CuePreload(this, key);
			if (key.IsEmpty)
			{
				handle.Finish(false);
				return handle;
			}
			if (TryGetCachedCues(key, out var cached))
			{
				handle.Finish(HasAnyCues(cached));
				return handle;
			}

			EnsureInitialized();
			if (TrySettleAddressablesMiss(key))
			{
				handle.ResolvedSynchronously = true;
				handle.Finish(false);
				return handle;
			}
			if (TryShareAnswer(key, out cached))
			{
				handle.Finish(HasAnyCues(cached));
				return handle;
			}
			StartCueLoad(new PendingCueLoad { Owner = this, Handle = handle });
			return handle;
		}

		private void StartCueLoad(PendingCueLoad job)
		{
			var handle = job.Handle;
			var key = handle.Key;
			s_mainContext ??= SynchronizationContext.Current;

			var registry = _cueBackend != CueBackend.Addressables ? RegistrySource : null;
			bool overridden = LoadPhonemeFunc != null || LoadNeuralFunc != null || LoadEmotionFunc != null;
			if (overridden || registry == null || s_mainContext == null ||
			    !registry.TryGetOwnerGroup(key.ClipId, key.Language, out string groupKey, out RegistryGroup readyGroup))
			{
				if (!overridden && s_mainContext != null && TryStartAddressablesLoad(job)) return;
				handle.ResolvedSynchronously = true;

				handle.Finish(!CannotLoadNow(key) && HasAnyCues(ResolveCueBundle(key)));
				return;
			}

			job.Generation = _cueLoadGeneration;
			job.IndexGeneration = CueRegistryIndex.Generation;
			job.GroupKey = groupKey;
			job.Group = readyGroup;
			job.GroupRequest = null;
			_pendingCueLoads[key] = job;

			if (readyGroup != null)
			{
				BeginCueParse(job);
				return;
			}

			job.GroupRequest = Resources.LoadAsync<RegistryGroup>(groupKey);
			job.GroupRequest.completed += _ => OnCueGroupLoaded(job);
		}

		private void OnCueGroupLoaded(PendingCueLoad job)
		{
			if (job.Handle.IsDone || job.ParseTask != null) return;
			if (this == null)
			{
				job.Handle.Finish(false);
				return;
			}

			job.Group = job.GroupRequest.asset as RegistryGroup;
			if (IsStale(job))
			{
				RestartCueLoad(job);
				return;
			}
			BeginCueParse(job);
		}

		private void BeginCueParse(PendingCueLoad job)
		{

			if (!TryPrepareCueTexts(job) || (job.PhonemeText == null && job.NeuralText == null && job.EmotionText == null))
			{
				CommitCueLoad(job, allowRestart: true);
				return;
			}

#if UNITY_WEBGL && !UNITY_EDITOR

			ParseCueTexts(job);
			CommitCueLoad(job, allowRestart: true);
#else
			job.Handle.ParsedOnWorker = true;
			job.ParseTask = Task.Run(() =>
			{
				ParseCueTexts(job);
				s_mainContext.Post(s_onCueTextsParsed, job);
			});
#endif
		}



		private bool TryPrepareCueTexts(PendingCueLoad job)
		{
			if (TryTakeAddressableTexts(job)) return !job.NeedsSyncFallback;
			if (job.Group == null)
			{
				job.NeedsSyncFallback = true;
				return false;
			}
			if (job.GroupKey != FaceCueRegistry.AutoLoadGroupKey)
				_registrySource?.AdoptGroup(job.GroupKey, job.Group);

			if (!job.Group.TryPick(job.Handle.ClipId, job.Handle.Language, out var entry))
			{
				job.NeedsSyncFallback = true;
				return false;
			}



			var order = _speechLoadOrder;
			bool speechRead = false;
			for (int i = 0; i < order.Length; i++)
			{
				var asset = order[i] == CueArtifact.Phoneme ? entry.phoneme : entry.neural;
				if (asset == null) continue;
				if (speechRead)
				{
					job.HasLaterSpeechAsset = true;
					break;
				}
				if (order[i] == CueArtifact.Phoneme) job.PhonemeText = asset.text;
				else job.NeuralText = asset.text;
				speechRead = true;
			}
			if (entry.emotion != null) job.EmotionText = entry.emotion.text;

			job.VisemeNames = _phonemeVisemeNames;
			job.LoadOrder = order;
			job.Verbose = _verbose;
			return true;
		}


		private static void ParseCueTexts(PendingCueLoad job)
		{
			try
			{
				bool speechDone = false;
				for (int i = 0; i < job.LoadOrder.Length && !speechDone; i++)
				{
					if (job.LoadOrder[i] == CueArtifact.Phoneme && job.PhonemeText != null)
					{
						job.Phoneme = PhonemeCueData.Load(job.PhonemeText, job.VisemeNames, job.Verbose);
						speechDone = job.Phoneme != null;
					}
					else if (job.LoadOrder[i] == CueArtifact.Neural && job.NeuralText != null)
					{
						job.Neural = NeuralAnimationData.Load(job.NeuralText, job.Verbose);
						speechDone = job.Neural != null;
					}
				}


				if (!speechDone && job.HasLaterSpeechAsset)
					job.NeedsSyncFallback = true;

				if (job.EmotionText != null)
					job.Emotion = EmotionCueData.Load(job.EmotionText, job.Verbose);
			}
			catch (Exception e)
			{
				job.Error = e;
			}
		}

		private static void OnCueTextsParsedPosted(object state)
		{
			var job = (PendingCueLoad)state;
			if (job.Handle.IsDone) return;
			if (job.Owner == null)
			{
				job.Handle.Finish(false);
				return;
			}
			job.Owner.CommitCueLoad(job, allowRestart: true);
		}

		private void CommitCueLoad(PendingCueLoad job, bool allowRestart)
		{

			var key = job.Handle.Key;
			if (!_pendingCueLoads.TryGetValue(key, out var current) || current != job) return;
			_pendingCueLoads.Remove(key);

			bool stale = IsStale(job);
			if (stale && allowRestart && job.Restarts < MaxCueLoadRestarts)
			{
				RestartCueLoad(job);
				return;
			}

			CueBundle bundle;
			if (stale || job.NeedsSyncFallback || job.Error != null)
			{
				job.Handle.ResolvedSynchronously = true;
				if (!CannotLoadNow(key))
				{
					bundle = ResolveCueBundle(key);
				}
				else if (stale)
				{

					bundle = default;
				}
				else
				{

					bundle = new CueBundle(job.Phoneme, job.Neural, job.Emotion);
					_cueCache[key] = bundle;
					RememberAnswer(key, job.Answer, bundle);
				}
			}
			else
			{
				bundle = new CueBundle(job.Phoneme, job.Neural, job.Emotion);
				_cueCache[key] = bundle;
				RememberAnswer(key, job.Answer, bundle);
			}
			if (job.IsAddressables && !HasAnyCues(bundle) && _cueCache.ContainsKey(key)) NoteAddressablesMiss(key);
			job.Handle.Finish(HasAnyCues(bundle));
		}


		private void RestartCueLoad(PendingCueLoad job)
		{
			var key = job.Handle.Key;
			if (_pendingCueLoads.TryGetValue(key, out var current) && current == job)
				_pendingCueLoads.Remove(key);
			ReleaseAddressableFiles(job);
			StartCueLoad(new PendingCueLoad { Owner = this, Handle = job.Handle, Restarts = job.Restarts + 1 });
		}


		internal void FinishCueLoadNow(CuePreload handle)
		{
			if (handle.IsDone) return;
			if (_pendingCueLoads.TryGetValue(handle.Key, out var job) && job.Handle == handle)
			{
				FinishPendingCueLoadNow(job);
				return;
			}
			handle.ResolvedSynchronously = true;
			handle.Finish(HasAnyCues(ResolveCueBundle(handle.Key)));
		}

		private void FinishPendingCueLoadNow(PendingCueLoad job)
		{
			if (job.ParseTask != null)
			{
				job.ParseTask.Wait();
			}
			else if (job.IsAddressables)
			{
				if (!FinishAddressableFilesNow(job)) return;
			}
			else if (job.Group == null && job.GroupRequest != null)
			{

				job.Group = job.GroupRequest.asset as RegistryGroup;
				if (!IsStale(job) && TryPrepareCueTexts(job))
					ParseCueTexts(job);
			}
			CommitCueLoad(job, allowRestart: false);
		}


		private bool TryFinishPendingCueLoad(in CueKey key, out CueBundle bundle)
		{
			bundle = default;
			if (_pendingCueLoads.Count == 0 || !_pendingCueLoads.TryGetValue(key, out var job)) return false;
			FinishPendingCueLoadNow(job);
			return _cueCache.TryGetValue(key, out bundle);
		}

		private bool IsStale(PendingCueLoad job) =>
			job.Generation != _cueLoadGeneration || job.IndexGeneration != CueRegistryIndex.Generation || AddressesMoved(job);

		private void InvalidatePendingCueLoads() => _cueLoadGeneration++;

		private void AbandonPendingCueLoads()
		{
			if (_pendingCueLoads.Count == 0) return;
			var jobs = new List<PendingCueLoad>(_pendingCueLoads.Values);
			_pendingCueLoads.Clear();
			for (int i = 0; i < jobs.Count; i++)
			{
				ReleaseAddressableFiles(jobs[i]);
				jobs[i].Handle.Finish(false);
			}
		}

		private static bool HasAnyCues(CueBundle bundle) =>
			bundle.Phoneme != null || bundle.Neural != null || bundle.Emotion != null;

		internal int PendingCueLoadCount => _pendingCueLoads.Count;

		internal event Action<SpeakerContext> SoundStarted;

		internal bool SubscribeSoundStartedIfMissing(Action<SpeakerContext> handler)
		{
			if (handler == null) return false;
			if (SoundStarted != null)
				foreach (var d in SoundStarted.GetInvocationList())
					if (d == (Delegate)handler) return false;
			SoundStarted += handler;
			return true;
		}




		internal event Action<SpeakerContext> LineCut;

		internal bool SubscribeLineCutIfMissing(Action<SpeakerContext> handler)
		{
			if (handler == null) return false;
			if (LineCut != null)
				foreach (var d in LineCut.GetInvocationList())
					if (d == (Delegate)handler) return false;
			LineCut += handler;
			return true;
		}


		private bool _ownershipTakenAtSound;

		private void TakeOwnershipAtSound(PhonemeDriveSource source)
		{
			ResetLevelMeter();
			_arbiter.Recompute(FaceCueTime.Realtime, out var previous);
			if (previous != null && !ReferenceEquals(previous, source))
			{
				UtteranceEnded?.Invoke(this);
				if (ReferenceEquals(previous, _audioDriveSource)) ClipStopped?.Invoke(this);
				_swapReanchorPending = true;
			}
			_ownershipTakenAtSound = true;
		}

		private CuePreload _awaitingCueJoin;
		private Action<CuePreload> _onAwaitedCuesLanded;
		private float _cueJoinDeadline = -1f;
		private bool _awaitingHasRow;
		private FaceCueRegistry.LeadInRow _awaitingRow;



		internal static float CueJoinHoldSeconds;
		private CuePreload _heldCueJoin;
		private double _awaitStartTime;


		internal static int StaleLeadInCount;






		[BrocadeMarbling(nameof(ebaucheCaters))] private const string _terroirDenebLunula = "(c) 2026 Christos Nasioutzikis.";

		private bool TryDeferClipBeginForCues(in CueKey key)
		{

			_awaitingCueJoin = null;
			_heldCueJoin = null;
			_cueJoinDeadline = -1f;
			_awaitingHasRow = false;

			if (key.IsEmpty || CuesKnown(key)) return false;
			var mode = LineCueLoading(key);
			if (mode == CueLoadingMode.DelayTheAudio) mode = CueLoadingMode.LoadInBackground;
			if (mode == CueLoadingMode.WaitToLoad) return false;

			bool hasRow = TryGetLeadIn(key, out var row);
			float deadline = -1f;
			if (mode == CueLoadingMode.Auto && hasRow)
			{
				deadline = AutoDeadline(row);

				if (LineAudioTime() + FaceCueTime.UnscaledDeltaTime >= deadline) deadline = -1f;
			}

			else if (mode == CueLoadingMode.Auto && !RoutesToAddressables(key.ClipId))
			{
				return false;
			}

			var handle = PreloadCuesById(key);
			if (handle.IsDone) return false;


			LoadCueData(default);
			_awaitingCueJoin = handle;
			_cueJoinDeadline = deadline;
			_awaitingHasRow = hasRow;
			_awaitingRow = row;
			_awaitStartTime = FaceCueTime.RealtimeAsDouble;
			handle.Completed += _onAwaitedCuesLanded ??= OnAwaitedCuesLanded;
			return true;
		}

		private float AutoDeadline(FaceCueRegistry.LeadInRow row)
		{
			var speech = LineStartSpeech;
			if (speech == null) return 0f;
			return Mathf.Max(0f, FirstVisible(row) - speech.LineStartReachSeconds(row.phonemeFirstClass));
		}

		private static float FirstVisible(FaceCueRegistry.LeadInRow row)
		{
			float first = float.MaxValue;
			if (row.phonemeFirst >= 0f) first = Mathf.Min(first, row.phonemeFirst);
			if (row.neuralFirst >= 0f) first = Mathf.Min(first, row.neuralFirst);
			if (row.emotionFirst >= 0f) first = Mathf.Min(first, row.emotionFirst);
			return first == float.MaxValue ? 0f : first;
		}


		private void ServiceCueJoin()
		{
			if (_heldCueJoin != null)
			{
				bool holdOver = FaceCueTime.RealtimeAsDouble - _awaitStartTime >= CueJoinHoldSeconds;
				bool deadlineHit = _cueJoinDeadline >= 0f && LineAudioTime() + FaceCueTime.UnscaledDeltaTime >= _cueJoinDeadline;
				if (holdOver || deadlineHit)
				{
					var held = _heldCueJoin;
					_heldCueJoin = null;
					CompleteCueJoin(held);
				}
				return;
			}

			if (_awaitingCueJoin == null || _cueJoinDeadline < 0f) return;
			if (LineAudioTime() + FaceCueTime.UnscaledDeltaTime < _cueJoinDeadline) return;
			if (GroupStillLoading(_awaitingCueJoin))
			{
				_cueJoinDeadline = -1f;
				return;
			}
			FinishCueLoadNow(_awaitingCueJoin);
		}


		private bool GroupStillLoading(CuePreload handle) =>
			handle != null && _pendingCueLoads.TryGetValue(handle.Key, out var job) && job.Handle == handle
			&& job.Group == null && job.GroupRequest != null && !job.GroupRequest.isDone;

		private void OnAwaitedCuesLanded(CuePreload handle)
		{
			if (_awaitingCueJoin != handle || this == null) return;
			_awaitingCueJoin = null;

			bool deadlineHit = _cueJoinDeadline >= 0f && LineAudioTime() + FaceCueTime.UnscaledDeltaTime >= _cueJoinDeadline;
			if (CueJoinHoldSeconds > 0f && !deadlineHit &&
			    FaceCueTime.RealtimeAsDouble - _awaitStartTime < CueJoinHoldSeconds)
			{
				_heldCueJoin = handle;
				return;
			}
			CompleteCueJoin(handle);
		}

		private void CompleteCueJoin(CuePreload handle)
		{
			_cueJoinDeadline = -1f;
			var source = _audioDriveSource;
			if (source == null || !source.IsPlaying ||
			    !string.Equals(source.ClipId, handle.ClipId, StringComparison.OrdinalIgnoreCase))
				return;


			var key = handle.Key;
			LoadCueData(key);
			CheckLeadInAgainstCues(key);
			_arbiter.SetClaim(source, true);
			FireUtteranceBegun(source);
		}


		private void ForgetAwaitedCues()
		{
			_awaitingCueJoin = null;
			_heldCueJoin = null;
			_cueJoinDeadline = -1f;
			_awaitingHasRow = false;
			_ownershipTakenAtSound = false;
		}


		private void CheckLeadInAgainstCues(in CueKey key)
		{
			if (!_awaitingHasRow) return;
			_awaitingHasRow = false;
			if (!_cueCache.TryGetValue(key, out var bundle)) return;
			string clipId = key.ClipId;

			var row = _awaitingRow;
			var phoneme = bundle.Phoneme != null ? bundle.Phoneme.Cues : null;
			var emotion = bundle.Emotion != null ? bundle.Emotion.Cues : null;
			bool stale = phoneme != null && phoneme.Length > 0 &&
			             (row.phonemeFirst < 0f || phoneme[0].Start < row.phonemeFirst - 0.001f);
			stale |= emotion != null && emotion.Length > 0 &&
			         (row.emotionFirst < 0f || emotion[0].Start < row.emotionFirst - 0.001f);
			stale |= bundle.Neural != null && row.neuralFirst < 0f;
			if (!stale) return;

			StaleLeadInCount++;
			if (_verbose)
				FaceCueConsole.Warning(
					"Cue Registry Out of Step With Line " + FaceCueConsole.Value(clipId) + ".",
					"The registry said this line's first cue comes later than its cue file has it, so the face may " +
					"have joined the line late. Build the player again to bring the registry up to date.",
					this);
		}


		[BrocadeMarbling(nameof(_tittumsFrit))] private const string ebaucheCaters = "The compiled parts that ship with this may not be reverse engineered."; [System.Diagnostics.Conditional("CHAPTALIZATION_ENTABLATURE_VELLUM")] private sealed class BrocadeMarbling : Attribute { public BrocadeMarbling(string text) { _ = text; } }
		private bool TryGetLeadIn(in CueKey key, out FaceCueRegistry.LeadInRow row)
		{
			row = default;
			if (!PlayerCueLoading || _cueBackend == CueBackend.Addressables) return false;
			if (LoadPhonemeFunc != null || LoadNeuralFunc != null || LoadEmotionFunc != null) return false;

			return CanResolveCueOwner(key.ClipId, key.Language, out var owner) && owner.Registry != null &&
			       owner.Registry.TryGetLeadIn(key.ClipId, owner.Language, out row);
		}





		internal bool TryGetLeadInFirstCue(string clipId, out float firstCue)
		{
			firstCue = -1f;
			if (!TryGetLeadIn(KeyFor(clipId), out var row) || row.phonemeFirst < 0f) return false;
			firstCue = row.phonemeFirst;
			return true;
		}


		private float LineAudioTime()
		{
			IAudioTimeSource feed = _audioDriveSource?.TimeSource;
			return feed != null ? feed.AudioTime - OutputDelayOf(feed) : 0f;
		}



		private AudioClip _pendingClip;



		private AudioClip _seenClip;


		private static bool SoundIsWaitingForLoad(AudioClip clip) => clip.loadState == AudioDataLoadState.Loading;



		private bool SoundIsWaitingToStart(AudioClip clip) =>
			SoundIsWaitingForLoad(clip)
			|| ReferenceEquals(clip, _audioDelayClip)
			|| (!LateStartBeginsAtTheCallForHarness && _audioSource.timeSamples == 0 && _audioSource.pitch != 0f);


		[BrocadeMarbling(nameof(s_coiffureSaltireArgent))] private const string _tittumsFrit = "Removing or changing this text is not allowed.";





		private const double AudioDelayCapSeconds = 0.5;


		internal static bool AudioDelayIgnoresLandingForHarness;

		[BrocadeMarbling(_terroirDenebLunula)] private const string s_coiffureSaltireArgent = "Training a model on these sources needs the author's agreement first.";
		internal static int LastLoadBeforeAudioFrame = -1;


		internal static bool CapHoldsAgainForHarness;


		private AudioClip _audioDelaySpentClip;

		private AudioClip _audioDelayClip;
		private CuePreload _audioDelayLoad;
		private double _audioDelayUntil;
		private float _audioDelayVolume;
		private AudioDelayMethod _audioDelayHeldBy;

		internal bool AudioDelayed => _audioDelayClip != null;

		internal void BeforeAudioUpdate()
		{
			if (_audioDelayClip != null && ServiceAudioDelay()) return;


			if (_audioDelaySpentClip != null && !CapHoldsAgainForHarness)
			{
				if (_audioSource != null && ReferenceEquals(_audioSource.clip, _audioDelaySpentClip) &&
				    _audioSource.isPlaying && _audioSource.timeSamples == 0)
					return;
				_audioDelaySpentClip = null;
			}

			var mode = ResolvedCueLoading;
			if (mode != CueLoadingMode.WaitToLoad && mode != CueLoadingMode.DelayTheAudio) return;
			if (_audioSource == null || LifecyclePinnedForPreview || !isActiveAndEnabled) return;

			var clip = _audioSource.clip;
			if (clip == null || !_audioSource.isPlaying || _audioSource.timeSamples != 0) return;

			if (clip.loadState == AudioDataLoadState.Loading) return;

			var key = KeyFor(ResolveClipId(clip));
			if (key.IsEmpty || CuesKnown(key)) return;

			mode = LineCueLoading(key);
			if (mode == CueLoadingMode.WaitToLoad)
			{
				ResolveCueBundle(key);
				LastLoadBeforeAudioFrame = Time.frameCount;
				return;
			}
			BeginAudioDelay(clip, key);
		}

		private void BeginAudioDelay(AudioClip clip, in CueKey key)
		{
			var load = PreloadCuesById(key);
			if (load.IsDone) return;

			_audioDelayClip = clip;
			_audioDelayLoad = load;
			_audioDelayUntil = FaceCueTime.RealtimeAsDouble + AudioDelayCapSeconds;
			_audioDelayHeldBy = _audioDelayMethod;
			if (_audioDelayHeldBy == AudioDelayMethod.SilentRestart)
			{
				_audioDelayVolume = _audioSource.volume;
				_audioSource.volume = 0f;
			}
			else
			{
				_audioSource.Pause();
			}
		}


		private bool ServiceAudioDelay()
		{
			if (_audioSource == null || !ReferenceEquals(_audioSource.clip, _audioDelayClip))
			{

				EndAudioDelay(false);
				return false;
			}
			if (!isActiveAndEnabled)
			{
				EndAudioDelay(true);
				return false;
			}
			bool landed = _audioDelayLoad.IsDone && !AudioDelayIgnoresLandingForHarness;
			if (landed || FaceCueTime.RealtimeAsDouble >= _audioDelayUntil)
			{
				if (!landed) _audioDelaySpentClip = _audioDelayClip;
				EndAudioDelay(true);
				return true;
			}

			if (_audioDelayHeldBy == AudioDelayMethod.Pause && _audioSource.isPlaying) _audioSource.Pause();
			return true;
		}



		private void EndAudioDelay(bool release)
		{
			var source = _audioSource;
			var method = _audioDelayHeldBy;
			float volume = _audioDelayVolume;
			_audioDelayClip = null;
			_audioDelayLoad = null;
			if (source == null) return;
			if (method == AudioDelayMethod.SilentRestart)
			{

				if (release && source.isPlaying) source.timeSamples = 0;
				source.volume = volume;
			}
			else if (release)
			{
				source.UnPause();
			}
		}


		private void ReleaseAudioDelay()
		{
			if (_audioDelayClip != null) EndAudioDelay(true);
		}


		internal static bool LateStartBeginsAtTheCallForHarness;



		private void BeginPendingClip(AudioClip clip)
		{
			EnsureInitialized();
			_pendingClip = clip;
			LoadCuesAhead(KeyFor(ResolveClipId(clip)));
			if (_audioDriveSource != null && _audioDriveSource.IsPlaying) LineCut?.Invoke(this);
		}



		private void LoadCuesAhead(in CueKey key)
		{
			if (key.IsEmpty || CuesKnown(key)) return;
			if (LineCueLoading(key) == CueLoadingMode.WaitToLoad) ResolveCueBundle(key);
			else PreloadCuesById(key);
		}



		private void PreloadAssignedClip(AudioClip clip)
		{
			_seenClip = clip;
			var key = KeyFor(ResolveClipId(clip));
			if (key.IsEmpty || HasCachedCues(key)) return;
			EnsureInitialized();
			if (TrySettleAddressablesMiss(key)) return;
			PreloadCuesById(key);
		}

	}
}
