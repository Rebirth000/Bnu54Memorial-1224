// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if FACECUE_OVRLIPSYNC
using System.Globalization;
#endif
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{







	public partial class SpeechDriver
	{
#if FACECUE_OVRLIPSYNC


		private const float MaxRecognizerWatchStepSeconds = 0.1f;



		private const float RecognizerAudioMovingWindowSeconds = 0.1f;
		private float _recognizerAudioMovedAt = float.NegativeInfinity;

		private IVisemeStreamSource _watchedRecognizer;
		private float _recognizerSilentSeconds;
		private long _recognizerFramesSeen = -1;
		private long _recognizerCallbackAudioSeen = -1;
		private float _recognizerAudioTimeSeen = float.NaN;
		private bool _recognizerRestarted;
#endif


		private void StepRecognizerWatch()
		{
#if FACECUE_OVRLIPSYNC
			if (!Application.isPlaying || _modePinned) return;


			var source = _visemeStreamProcessor != null ? _visemeStreamProcessor.InstalledSource : null;
			bool watched = source != null
			               && _currentClipDriveMode == DriveMode.VisemeStreamDrive
			               && _visemeStreamLifetime == LiveModeLifetime.Running
			               && _visemeSourceKind == VisemeSourceKind.MetaOVRLipSync
			               && MetaVisemeSourceHook.FramesDelivered != null
			               && source is Behaviour behaviour && behaviour != null && behaviour.isActiveAndEnabled;
			if (!watched)
			{
				ForgetRecognizerProgress();
				return;
			}


			if (!ReferenceEquals(source, _watchedRecognizer))
			{
				_watchedRecognizer = source;
				_recognizerRestarted = false;
				ForgetRecognizerProgress();
			}

			long frames = MetaVisemeSourceHook.FramesDelivered(source);
			if (frames < 0) return;

			bool audioMoving = RecognizerAudioMoving(source);
			bool produced = _recognizerFramesSeen >= 0 && frames != _recognizerFramesSeen;
			bool firstLook = _recognizerFramesSeen < 0;
			_recognizerFramesSeen = frames;

			if (produced || firstLook)
			{
				_recognizerSilentSeconds = 0f;
				return;
			}
			if (!audioMoving) return;

			_recognizerSilentSeconds += Mathf.Min(FaceCueTime.UnscaledDeltaTime, MaxRecognizerWatchStepSeconds);
			if (_recognizerSilentSeconds < _liveRecognizer.RecoverAfterSeconds) return;

			float silentFor = _recognizerSilentSeconds;
			_recognizerSilentSeconds = 0f;
			if (!_recognizerRestarted) RestartSilentRecognizer(source, silentFor);
			else GiveUpSilentRecognizer(silentFor);
#endif
		}

#if FACECUE_OVRLIPSYNC



		private bool RecognizerAudioMoving(IVisemeStreamSource source)
		{
			var ctx = _speakerContext;
			if (ctx == null) return false;

			bool moved;
			if (ctx.IsMicBacked)
			{
				long received = MetaVisemeSourceHook.CallbackAudioReceived != null
					? MetaVisemeSourceHook.CallbackAudioReceived(source)
					: -1;
				moved = received >= 0 && _recognizerCallbackAudioSeen >= 0 && received != _recognizerCallbackAudioSeen;
				_recognizerCallbackAudioSeen = received;
			}
			else
			{
				if (!_isPlaying) return false;


				LineAudio audio = ctx.ActiveLineAudio;
				if (audio.Voice != null && !audio.IsLoaded) return false;
				float time = ctx.AudioTime;
				moved = !float.IsNaN(_recognizerAudioTimeSeen) && time > _recognizerAudioTimeSeen;
				_recognizerAudioTimeSeen = time;
			}

			float now = FaceCueTime.UnscaledTime;
			if (moved) _recognizerAudioMovedAt = now;
			return now - _recognizerAudioMovedAt <= RecognizerAudioMovingWindowSeconds;
		}

		private void ForgetRecognizerProgress()
		{
			_recognizerSilentSeconds = 0f;
			_recognizerFramesSeen = -1;
			_recognizerCallbackAudioSeen = -1;
			_recognizerAudioTimeSeen = float.NaN;
			_recognizerAudioMovedAt = float.NegativeInfinity;
		}

		private void RestartSilentRecognizer(IVisemeStreamSource source, float silentFor)
		{

			string facts = RecognizerWatchFacts(silentFor);
			_recognizerRestarted = true;
			MetaVisemeSourceHook.RecoverRecognizer?.Invoke(source);

			FaceCueConsole.Error(
				"[FCR-0020] Live Viseme Recognizer Restarted on Character " +
				FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"The character was speaking, but its recognizer produced no mouth shapes for " + facts + ". None of " +
				"the recognizer's own checks caught this. FaceCue dropped every recognizer, background thread and " +
				"preparation the character held and started one recognizer from scratch on the main thread, which " +
				"the character keeps until it is loaded again, so the mouth moves again from here. This is an " +
				"internal fault. Please report code FCR-0020 to the developer for investigation.",
				this);
		}

		private void GiveUpSilentRecognizer(float silentFor)
		{
			string facts = RecognizerWatchFacts(silentFor);
			_metaSourceBuildFailed = true;
			_metaSourceFailureDetail = "no mouth shapes after a restart from scratch";

			FaceCueConsole.Error(
				"[FCR-0021] Live Viseme Recognizer Could Not Recover on Character " +
				FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"The character was speaking, but its recognizer produced no mouth shapes for " + facts + ", even after " +
				"it was restarted from scratch. Live Viseme cannot run for this character, so this line and the ones " +
				"after it move on down the Fallback Chain. This is an internal fault. Please report code FCR-0021 to " +
				"the developer for investigation.",
				this);

			ResolveClipDriveMode(_speakerContext);
		}

		private string RecognizerWatchFacts(float silentFor)
		{
			var ctx = _speakerContext;
			string audio = ctx != null && ctx.IsMicBacked
				? "a microphone"
				: ctx != null && ctx.ActiveLineAudio.IsLiveVoice
					? "a live voice"
					: "clip " + FaceCueConsole.Value(_activeClipId);
			return FaceCueConsole.Value(silentFor.ToString("F1", CultureInfo.InvariantCulture)) + " seconds while " +
			       audio + " played. Recognize On was " +
			       FaceCueConsole.Value(_liveRecognizer.RecognizesInBackground ? "Background" : "Main Thread") +
			       ", Prepare On " +
			       FaceCueConsole.Value(_liveRecognizer.PreparesInBackground ? "Background" : "Main Thread") +
			       ", Keep One Ready " + FaceCueConsole.Value(_liveRecognizer.KeepsSpareReady ? "On" : "Off") +
			       " and the platform " + FaceCueConsole.Value(RunningPlatformLabel());
		}
#endif
	}
}
