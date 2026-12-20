// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if FACECUE_OVRLIPSYNC
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{



















	/// <summary>
	/// The Meta OVRLipSync recognizer as a live viseme source for the Speech driver's Live Viseme
	/// mode. Inherits <see cref="OVRLipSyncContext"/>, so the engine and FaceCue's adapter are a
	/// single component, and hands its own viseme frame to FaceCue to map and apply.
	/// </summary>
	/// <remarks>
	/// Recognizes a microphone or a clip playing on its GameObject's AudioSource, and a line the
	/// character plays through its Voice Source. In Live Viseme the Speech driver adds it for you: to
	/// the character's AudioSource when it has one, otherwise to the character itself. A microphone
	/// needs the AudioSource, a Voice Source line does not. Reference backend behind the
	/// <c>FACECUE_OVRLIPSYNC</c> guard, never part of the shippable core.
	/// </remarks>
	public sealed class MetaVisemeSource : OVRLipSyncContext, IVisemeStreamSource, IManualLabelFeed, IManualLabelFrontier,
		ILabelRecognizer
	{


		private static readonly string[] s_ModelLabels =
			Enum.GetNames(typeof(OVRLipSync.Viseme));

		[Tooltip("Silence this source's audio output, so it does not feed back or monitor itself. " +
		         "On for a microphone, off for a clip you want to hear. The driver sets this for " +
		         "you on sources it builds. Set it yourself on a source you place by hand.")]
		[SerializeField] private bool _silenceOutput;

		/// <summary>
		/// Whether the recognizer silences its own audio output. True for a microphone (kills
		/// feedback / self-monitoring), false for a clip you want to hear. Drives
		/// <see cref="OVRLipSyncContext.audioLoopback"/>.
		/// </summary>
		public bool SilenceOutput
		{
			get => _silenceOutput;
			set => _silenceOutput = value;
		}











		private void LateUpdate()
		{
			audioLoopback = !_silenceOutput;
			if (audioSource != null && audioSource.mute) audioSource.mute = false;



			if (_heldForFreeze) return;



			if (Context == 0) HarvestPreparedContext();

			if (_manualEngaged && Time.frameCount > _lastAdvanceFrame + 1)
			{
				_manualEngaged = false;
				skipAudioSource = false;
				_labelFeed?.Reset();



				if (!_rescuedThisLine) _backgroundRescues = 0;
				_rescuedThisLine = false;
			}




			if (!RecognizesInBackground) PrepareSpareIfWanted();
		}




		internal static void StartEngine()
		{
			if (OVRLipSync.IsInitialized() == OVRLipSync.Result.Success) return;
			MetaRecognizerWarmUp.EngineFormat(out int sampleRate, out int bufferSize);
			var result = OVRLipSync.EnsureInitialized(sampleRate, bufferSize);
			if (result != OVRLipSync.Result.Success)
				throw new InvalidOperationException("the Meta recognizer engine did not start (" + result + ")");
		}



		private void OnEnable()
		{
			StartEngine();
		}


		private void OnDisable()
		{
			_labelFeed?.StopBackground();
		}










		private OvrLabelFeed _labelFeed;
		private bool _catchUpEverything = true;
		private float _missedAudioLimitSeconds = LiveRecognizerSettings.DefaultMissedAudioLimitSeconds;
		private bool _heldForFreeze;
		private bool _recognizeInBackground;
		private bool _waitWhenBehind;
		private bool _manualEngaged;
		private int _lastAdvanceFrame = -1;


		private bool _contextMissedAdvance;



		private int _backgroundRescues;
		private bool _rescuedThisLine;
		private bool _backgroundGivenUp;


		private bool _recovered;


		private bool RecognizesInBackground => _recognizeInBackground && !_backgroundGivenUp;


		protected override bool CreateContextOnAwake => false;





		private void EnsureFirstContext()
		{
			if (Context != 0 || (RecognizesInBackground && skipAudioSource)) return;
			if (OVRLipSync.IsInitialized() != OVRLipSync.Result.Success) return;
			BeginCleanContextForLine();
		}

		/// <summary>
		/// True while FaceCue feeds this recognizer the clip it is playing, in step with the clip's
		/// position. False when the recognizer listens to its AudioSource on its own, as it does for a
		/// microphone.
		/// </summary>
		/// <remarks>
		/// The Speech driver turns this on when it plays a clip in Live Viseme. Your own code does not
		/// need it.
		/// </remarks>


		public bool ManualFeedActive => _manualEngaged && (CanProvideCleanContext || RecognizesInBackground);

		/// <summary>
		/// How the clip feed is doing: whether it is engaged, whether the recognizer is ready, and how
		/// much of the clip it has heard so far.
		/// </summary>
		/// <remarks>
		/// For finding out why the mouth is still while a clip plays. It tells a feed that has stopped
		/// apart from one that is hearing silence, which look the same on the face.
		/// </remarks>
		public LabelFeedStatus FeedStatus
		{
			get
			{
				bool contextReady = Context != 0 || RecognizesInBackground;
				long total = _labelFeed != null ? _labelFeed.HopsTotal : 0;

				if (!contextReady || _contextMissedAdvance)
					return new LabelFeedStatus(_manualEngaged, contextReady,
						LabelFeedStop.NoContext, 0, total, -1f);

				if (_labelFeed == null)
					return new LabelFeedStatus(_manualEngaged, contextReady,
						LabelFeedStop.NotEngaged, 0, 0, -1f);

				return new LabelFeedStatus(_manualEngaged, contextReady, _labelFeed.LastStop,
					_labelFeed.HopsLastAdvance, _labelFeed.HopsTotal, _labelFeed.LastHopPeak);
			}
		}



		internal float LastFedHopPeak => _labelFeed != null ? _labelFeed.LastHopPeak : -1f;

		/// <summary>
		/// Feeds the recognizer the clip up to <paramref name="audioSeconds"/>, so the viseme weights
		/// for that stretch can be read with <see cref="TryWeightsAt"/>.
		/// </summary>
		/// <param name="clip">The clip being played. Required.</param>
		/// <param name="audioSeconds">How far into the clip playback has reached, in seconds.</param>
		/// <remarks>
		/// The Speech driver calls this itself, once a frame, while it plays a clip in Live Viseme, so
		/// your own code does not need to.
		/// </remarks>
		public void AdvanceLabels(AudioClip clip, float audioSeconds) => Advance(LineAudio.Of(clip), audioSeconds);


		void IManualLabelFeed.AdvanceLabels(LineAudio audio, float audioSeconds) => Advance(audio, audioSeconds);

		private void Advance(LineAudio audio, float audioSeconds)
		{
			if (audio.Voice != null) _voiceAdvanceFrame = Time.frameCount;




			if (!RecognizesInBackground && Context == 0 && !CanProvideCleanContext)
			{
				_contextMissedAdvance = true;
				return;
			}

			_contextMissedAdvance = false;
			if (_labelFeed == null)
			{
				_labelFeed = new OvrLabelFeed(this);
				_labelFeed.CatchUpEverything = _catchUpEverything;
				_labelFeed.MissedAudioLimitSeconds = _missedAudioLimitSeconds;
			}
			ApplyFeedThreading();

			var fault = _labelFeed.CheckBackground(FaceCueTime.UnscaledDeltaTime);
			if (fault != LabelWorkerFault.None) RescueBackgroundRecognition(fault);

			if (!_manualEngaged)
			{
				_manualEngaged = true;
				skipAudioSource = true;


				_labelFeed.Reset();
			}

			_lastAdvanceFrame = Time.frameCount;
			_labelFeed.AdvanceTo(audio, audioSeconds);
		}

		/// <summary>
		/// The viseme weights the recognizer heard at <paramref name="audioSeconds"/> into the clip.
		/// </summary>
		/// <param name="audioSeconds">A position in the clip, in seconds.</param>
		/// <param name="weights">When this returns true, one weight per viseme, in the order of
		/// <see cref="ModelVisemeLabels"/>.</param>
		/// <returns>True when there are weights for that position. False when there is nothing to read
		/// yet, or while FaceCue is not feeding this recognizer a clip.</returns>
		/// <remarks>
		/// Asked past the newest point the recognizer has heard, this returns the newest weights. The
		/// Speech driver reads it while it plays a clip in Live Viseme.
		/// </remarks>
		public bool TryWeightsAt(float audioSeconds, out System.Collections.Generic.IReadOnlyList<float> weights)
		{
			weights = null;
			return _manualEngaged && _labelFeed != null && _labelFeed.TryWeightsAt(audioSeconds, out weights);
		}


		/// <summary>
		/// How far into the clip the recognizer has heard, in seconds.
		/// </summary>
		/// <param name="seconds">The newest position heard, when this returns true.</param>
		/// <returns>False before any of the current line has been heard, or while FaceCue is not
		/// feeding this recognizer a clip.</returns>
		/// <remarks>
		/// The recognizer can run ahead of playback. The Speech driver reads this while it plays a clip in
		/// Live Viseme.
		/// </remarks>
		public bool TryGetNewestFrameSeconds(out float seconds)
		{
			seconds = 0f;
			return _manualEngaged && _labelFeed != null && _labelFeed.TryNewestFrameSeconds(out seconds);
		}

		bool ILabelRecognizer.ProcessHop(float[] interleaved, int channels)
		{





			PreprocessAudioSamples(interleaved, channels);
			return TryProcessAudioSamplesRaw(interleaved, channels);
		}

		void ILabelRecognizer.CopyVisemes(float[] into)
		{
			var visemes = GetCurrentPhonemeFrame().Visemes;
			int n = Mathf.Min(into.Length, visemes.Length);
			for (int i = 0; i < n; i++) into[i] = visemes[i];
		}

		int ILabelRecognizer.VisemeCount => GetCurrentPhonemeFrame().Visemes.Length;


		private void ApplyFeedThreading()
		{
			if (_labelFeed == null) return;
			_labelFeed.WaitWhenBehind = _waitWhenBehind;
			bool background = RecognizesInBackground;
			if (_labelFeed.RecognizesInBackground == background) return;
			if (background) _labelFeed.StartBackground(this);
			else
			{
				_labelFeed.StopBackground();
				EnsureOwnRecognizer();
			}
		}




		private void HoldForFreeze(bool held)
		{
			if (!held && _heldForFreeze) _labelFeed?.ResumeAfterHold();
			_heldForFreeze = held;
			if (held) skipAudioSource = true;
		}



		private void EnsureOwnRecognizer()
		{
			if (Context == 0 && !CanProvideCleanContext) RecreateContext();
		}




		private void RecoverRecognizer()
		{
			_recovered = true;
			_backgroundGivenUp = true;
			_backgroundRescues = 0;
			_rescuedThisLine = false;
			_labelFeed?.StopBackground(waitForThread: false);
			DropPreparedContexts();
			RecreateContext();


			_manualEngaged = false;
			_labelFeed?.Reset();
		}



		private void RescueBackgroundRecognition(LabelWorkerFault fault)
		{
			string detail = _labelFeed.BackgroundError;
			_labelFeed.StopBackground(waitForThread: false);
			_backgroundRescues++;
			_rescuedThisLine = true;

			string character = FaceCueConsole.Value(CharacterForMessages());
			if (_backgroundRescues < 2)
			{
				_labelFeed.StartBackground(this);
				FaceCueConsole.Warning(
					"Background Viseme Recognition Restarted on Character " + character + ".",
					"Reason: " + FaceCueConsole.Value(FaultName(fault)) + ". " + FaultExplanation(fault, detail) +
					" FaceCue started a new background thread with a recognizer of its own. It picks the line up from " +
					"where the audio is now, so the mouth may skip a moment of it. If this happens again before a line " +
					"finishes cleanly, this character recognizes on the main thread until it is loaded again.",
					this);
				return;
			}

			_backgroundGivenUp = true;
			EnsureOwnRecognizer();
			FaceCueConsole.Warning(
				"Background Viseme Recognition FAILURE on Character " + character + ".",
				"Reason: " + FaceCueConsole.Value(FaultName(fault)) + ". " + FaultExplanation(fault, detail) +
				" This is the second time with no clean line in between, so this character now recognizes its speech " +
				"on the main thread until it is loaded again. That costs a little of every frame while it speaks, plus " +
				"the recognizer setup at the start of each line wherever Prepare On puts it. Recognize On still reads " +
				"Background and applies again the next time the character loads.",
				this);
		}

		private static string FaultName(LabelWorkerFault fault)
		{
			switch (fault)
			{
				case LabelWorkerFault.ThreadEnded: return "Thread Ended";
				case LabelWorkerFault.ThreadNotStarted: return "Thread Not Started";
				case LabelWorkerFault.Stalled: return "Thread Stalled";
				case LabelWorkerFault.RecognizerNotCreated: return "Recognizer Not Created";
				case LabelWorkerFault.RecognitionFailing: return "Recognition Failing";
				default: return fault.ToString();
			}
		}

		private static string FaultExplanation(LabelWorkerFault fault, string detail)
		{
			string reported = string.IsNullOrEmpty(detail) ? "" : " It reported " + FaceCueConsole.Value(detail) + ".";
			switch (fault)
			{
				case LabelWorkerFault.ThreadEnded:
					return "The thread recognizing this character's speech in the background stopped running without " +
					       "being told to." + reported;
				case LabelWorkerFault.ThreadNotStarted:
					return "The thread that recognizes this character's speech in the background was asked to start, " +
					       "and two seconds later it still had not." + reported;
				case LabelWorkerFault.Stalled:
					return "Audio was waiting, but the background thread made no progress for half a second, longer " +
					       "than any recognition takes, so it is most likely stuck inside the recognizer. It was left " +
					       "behind with its recognizer, whose memory is freed if the thread ever finishes.";
				case LabelWorkerFault.RecognizerNotCreated:
					return "The background thread could not create a recognizer for this line, so it had nothing to " +
					       "recognize with." + reported;
				case LabelWorkerFault.RecognitionFailing:
					return "A tenth of a second of audio in a row could not be recognized on the background thread." +
					       reported;
				default:
					return reported.TrimStart();
			}
		}


		private string CharacterForMessages()
		{
			var brain = GetComponentInParent<FaceCueBrain>();
			return brain != null ? FaceCueConsole.CharacterName(brain) : gameObject.name;
		}

		void ILabelRecognizer.ResetState(int sampleRate)
		{






			ContextSampleRate = OVRLipSync.ContextRateFor(sampleRate);
			BeginCleanContextForLine();
		}



		private void UseCallbackRate()
		{

			if (WaitingForCleanContext) return;
			if (ContextSampleRate == 0 && (Context == 0 || ContextMatchesRate)) return;
			ContextSampleRate = 0;
			if (Context != 0 && !ContextMatchesRate) BeginCleanContextForLine();
		}

		/// <inheritdoc/>
		bool ILabelRecognizer.ReadyForHops => !WaitingForCleanContext;

		/// <summary>
		/// The names of the visemes Meta's lip-sync model recognises, in the order
		/// <see cref="CurrentWeights"/> lists them. Fixed for the component's lifetime.
		/// </summary>
		public IReadOnlyList<string> ModelVisemeLabels => s_ModelLabels;

		/// <summary>
		/// True while the Audio Source this component listens to is playing its sound, or while FaceCue is feeding
		/// it a line the character plays through its Voice Source. When it is false, FaceCue lets the mouth's shapes
		/// go rather than holding the last frame.
		/// </summary>
		/// <remarks>
		/// A clip set to load in the background counts from the moment its sound starts, not from the call that
		/// played it, since the sound waits for the load.
		/// </remarks>
		public bool IsActive =>
			(audioSource != null && audioSource.isPlaying
			 && (audioSource.clip == null || audioSource.clip.loadState != AudioDataLoadState.Loading))
			|| _voiceAdvanceFrame == Time.frameCount;




		private int _voiceAdvanceFrame = -1;

		/// <summary>
		/// How strongly each of the model's visemes shows in the newest frame, in
		/// <see cref="ModelVisemeLabels"/> order. Read it each frame and do not keep the list: it is
		/// overwritten in place.
		/// </summary>


		public IReadOnlyList<float> CurrentWeights =>
			_manualEngaged && _labelFeed != null && _labelFeed.RecognizesInBackground
			&& _labelFeed.TryNewestWeights(out var newest)
				? newest
				: GetCurrentPhonemeFrame().Visemes;

		/// <summary>
		/// When the newest frame was produced, in seconds of unscaled game time. For diagnostics only:
		/// FaceCue times the mouth by its own clock.
		/// </summary>
		public float FrameTimestamp => FaceCueTime.UnscaledTime;






#if UNITY_EDITOR
		[UnityEditor.InitializeOnLoadMethod]
#endif
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void RegisterFactory()
		{


			MetaVisemeSourceHook.Factory = host =>
			{
				StartEngine();
				return host.AddComponent<MetaVisemeSource>();
			};
			MetaVisemeSourceHook.SuppressAudioSourceFeed = source =>
			{
				if (source is MetaVisemeSource meta) meta.skipAudioSource = true;
			};
			MetaVisemeSourceHook.RestoreAudioSourceFeed = source =>
			{



				if (source is MetaVisemeSource meta && !meta.ManualFeedActive)
				{
					meta.skipAudioSource = false;
					meta.UseCallbackRate();
					meta.EnsureFirstContext();
				}
			};
			MetaVisemeSourceHook.ApplyRecognizerSettings = (source, settings) =>
			{
				if (!(source is MetaVisemeSource meta) || settings == null) return;
				meta._catchUpEverything = settings.CatchUp == LabelCatchUp.CatchUpEverything;
				meta._missedAudioLimitSeconds = settings.MissedAudioLimitSeconds;
				meta._waitWhenBehind = settings.IfRecognitionFallsBehind == RecognitionFallsBehind.RecognizeOnTheMainThread;
				if (meta._labelFeed != null)
				{
					meta._labelFeed.CatchUpEverything = meta._catchUpEverything;
					meta._labelFeed.MissedAudioLimitSeconds = meta._missedAudioLimitSeconds;
				}



				if (!meta._recovered)
				{
					meta.PrepareInBackground = settings.PreparesInBackground;
					meta.KeepSpareReady = settings.KeepsSpareReady;
					meta.FreeInBackground = settings.FreesInBackground;
					meta._recognizeInBackground = settings.RecognizesInBackground;
				}
				meta.ApplyFeedThreading();
				meta.EnsureFirstContext();
			};
			MetaVisemeSourceHook.SettleForPause = source =>
			{
				if (!(source is MetaVisemeSource meta)) return;

				meta._labelFeed?.StopBackground();
				meta.SettleForPause();
			};
			MetaVisemeSourceHook.HoldForFreeze = (source, held) =>
			{
				if (source is MetaVisemeSource meta) meta.HoldForFreeze(held);
			};
			MetaVisemeSourceHook.FramesDelivered = source =>
				source is MetaVisemeSource meta
					? System.Threading.Interlocked.Read(ref meta.CallbackFramesProduced)
					  + (meta._labelFeed != null ? meta._labelFeed.FramesDelivered : 0)
					: -1;
			MetaVisemeSourceHook.CallbackAudioReceived = source =>
				source is MetaVisemeSource meta ? meta.CallbackFeedCount : -1;
			MetaVisemeSourceHook.RecoverRecognizer = source =>
			{
				if (source is MetaVisemeSource meta) meta.RecoverRecognizer();
			};
			RecognizerWarmUpHook.WarmUp = MetaRecognizerWarmUp.LoadModel;
		}
	}
}
#endif
