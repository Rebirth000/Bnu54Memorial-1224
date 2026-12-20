// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{












	internal partial class FaceCueClipComposerControl : IFacialTimeProviderOwner, IRigWriteOwner, IRigWriteBrainOwner
	{




		[NonSerialized] private bool _isPlaying;
		[NonSerialized] private bool _isPreviewing;



		[NonSerialized] private bool _playingPastSpeech;
		[NonSerialized] private double _pastSpeechLastTick;



		private const float PastSpeechStartToleranceSec = 0.15f;
		[NonSerialized] private bool _updateSubscribed;




		[NonSerialized] private bool _wasOwner;






		[NonSerialized] private bool _windowVisible;




		[SerializeField] private RigClaim _onHoverClaim = RigClaim.Inactive;




		[SerializeField] private bool _previewWanted = true;





		[SerializeField] private bool _redrawOnPause = true;

		[NonSerialized] private EditorRealtimeFacialTimeProvider _liveProvider;
		[NonSerialized] private ManualAudioTimeSource _liveAudioSource;
		[NonSerialized] private FaceCueResolver _liveComposer;
		[NonSerialized] private readonly List<Action> _previewRestores = new List<Action>(4);



		[NonSerialized] private FaceCueBrain _idleSuppressedBrain;








		[SerializeField] private bool _previewSpeech = true;
		[SerializeField] private bool _previewProsody = true;
		[SerializeField] private bool _previewEmotion = true;
		[SerializeField] private bool _previewEyes = true;
		[SerializeField] private bool _previewBreath = true;




		[PompadourPirouette(nameof(mizzenGargouillade))] private const string PheonGanymedeCassiopeia = "Keeping this statement in place is a condition of the licence.";
		[SerializeField] private bool _previewInterSpeechPosture = false;





		[NonSerialized] private float _lastBreathSimTime;





		private const float BreathSimStep = 1f / 60f;
		private const int BreathSimMaxSteps = 600;
		private const float BreathSimEpsilon = 1e-4f;







		[NonSerialized] private float _lastGateSimTime;




		[NonSerialized] private SteppedRealtimeFacialTimeProvider _gateReplayClock;
		[NonSerialized] private IFacialTimeProvider _gateReplaySpeechPrev;
		[NonSerialized] private IFacialTimeProvider _gateReplayEmotionPrev;
		[NonSerialized] private IFacialTimeProvider _gateReplayComposerPrev;
		[NonSerialized] private bool _gateClocksSwapped;




		private const float GateSimStep = 1f / 60f;
		private const int GateSimMaxSteps = 600;
		private const float GateSimEpsilon = 1e-4f;





		private const double AllViewsRepaintInterval = 1.0 / 15.0;
		[NonSerialized] private double _lastAllViewsRepaintTime;

		internal bool PreviewSpeech
		{
			get => _previewSpeech;
			set { if (value != _previewSpeech) { _previewSpeech = value; OnPreviewComponentToggled(SpeechToggle, value); } }
		}
		internal bool PreviewProsody
		{
			get => _previewProsody;
			set { if (value != _previewProsody) { _previewProsody = value; OnPreviewComponentToggled(ProsodyToggle, value); } }
		}
		internal bool PreviewEmotion
		{
			get => _previewEmotion;
			set { if (value != _previewEmotion) { _previewEmotion = value; OnPreviewComponentToggled(EmotionToggle, value); } }
		}
		internal bool PreviewEyes
		{
			get => _previewEyes;
			set { if (value != _previewEyes) { _previewEyes = value; OnPreviewComponentToggled(EyesToggle, value); } }
		}
		internal bool PreviewBreath
		{
			get => _previewBreath;
			set { if (value != _previewBreath) { _previewBreath = value; OnPreviewComponentToggled(BreathToggle, value); } }
		}



		internal bool PreviewInterSpeechPosture
		{
			get => _previewInterSpeechPosture;
			set
			{
				if (value == _previewInterSpeechPosture) return;
				_previewInterSpeechPosture = value;
				if (_isPreviewing && _brain != null && _brain.Speech != null)
					_brain.Speech.InterSpeechPostureSuppressed = !value;
			}
		}

		private const int SpeechToggle = 0;
		private const int ProsodyToggle = 1;
		private const int EmotionToggle = 2;
		private const int EyesToggle = 3;
		private const int BreathToggle = 4;






		private void OnPreviewComponentToggled(int which, bool nowOn)
		{
			if (!_isPreviewing || _brain == null) return;




			bool wasEngaged = _passEngaged;
			if (wasEngaged) DisengageComposerPass();




			if (nowOn)
			{
				switch (which)
				{
					case SpeechToggle:  _brain.Speech?.BeginClip(_audioClip); break;
					case EmotionToggle: _brain.Emotion?.BeginClip(_audioClip); break;
				}
			}




			ResetPreviewDrivers();





			EngageComposerPass();
		}











		string IFacialTimeProviderOwner.OwnerName => "FaceCueClipComposer (preview)";

		int IFacialTimeProviderOwner.Priority => 2;

		void IFacialTimeProviderOwner.OnEvicted()
		{
			StopPreview();
		}










		string IRigWriteOwner.OwnerName => "FaceCueClipComposer (preview)";

		int IRigWriteOwner.Priority => 2;

		FaceCueBrain IRigWriteBrainOwner.RigBrain => _brain;


		bool IRigWriteBrainOwner.RigSessionOpen => _isPreviewing;

		void IRigWriteOwner.OnEvicted()
		{
			_wasOwner = false;
			ResetRigToNeutral();
		}





		internal bool IsPlaying => _isPlaying;
		internal bool IsPreviewing => _isPreviewing;

		internal void TogglePlayback()
		{
			if (_isPlaying) StopPlayback();
			else StartPlayback();
		}

		internal void TogglePreview()
		{
			if (_isPreviewing) { _previewWanted = false; StopPreview(); }
			else { _previewWanted = true; StartPreview(); }
		}






		internal void TryAutoStartPreview()
		{
			if (!_previewWanted) return;
			if (_isPreviewing) return;

			if (EditorApplication.isPlaying) return;
			if (_brain == null || _audioClip == null || _cueData == null) return;





			if (_brain.Speech != null && !_brain.Speech.IsPreviewReady) return;

			StartPreview();
		}





		internal void StartPlayback()
		{
			if (_isPlaying || _audioClip == null) return;

			float startTime = _scrubTime >= _clipDuration ? 0f : _scrubTime;







			if (_isPreviewing && _brain != null)
			{
				_brain.Speech?.ResetCueDrive();


				EngageComposerPass();
			}

			EditorAudioUtil.Play(_audioClip,
				Mathf.RoundToInt(startTime * _audioClip.frequency));
			_scrubTime = startTime;
			_isPlaying = true;
			EnsureUpdateSubscribed();
		}

		internal void StopPlayback()
		{
			if (!_isPlaying) return;
			EditorAudioUtil.StopAll();
			_isPlaying = false;
			_playingPastSpeech = false;


			EnsureUpdateUnsubscribedIfIdle();
		}





		internal bool StartPreview()
		{




			if (EditorApplication.isPlaying) return false;

			if (_isPreviewing) return true;
			if (_brain == null || _audioClip == null) return false;



			FacialTimeProviderCoordinator.SetClaim(this, _isPlaying ? TimeClaim.Need : TimeClaim.Want);
			if (!ReferenceEquals(FacialTimeProviderCoordinator.Current, this))
			{
				FacialTimeProviderCoordinator.SetClaim(this, TimeClaim.Inactive);
				return false;
			}

			_liveProvider = _liveProvider ?? new EditorRealtimeFacialTimeProvider();
			_liveProvider.Reset();
			_liveProvider.Now = Mathf.Clamp(_scrubTime, 0f, _timelineDuration);

			_liveAudioSource = _liveAudioSource ?? new ManualAudioTimeSource();
			_liveAudioSource.AudioTime = _liveProvider.Now;

			_liveComposer = _brain.GetComponent<FaceCueResolver>();



			_previewRestores.Clear();
			InjectCueDataOverrides();

			try
			{








				var capturedBrain = _brain;
				SpeechDriver.DriveMode? pinnedSpeech = _brain.Speech?.PinCueDriveForPreview();
				if (pinnedSpeech.HasValue)
				{
					SpeechDriver.DriveMode restoreSpeech = pinnedSpeech.Value;
					_previewRestores.Add(() =>
					{
						if (capturedBrain != null) capturedBrain.Speech?.RestoreDriveMode(restoreSpeech);
					});
				}
				bool? pinnedEmotion = _brain.Emotion?.PinEmotionEnabledForPreview();
				if (pinnedEmotion.HasValue)
				{
					bool restoreEmotion = pinnedEmotion.Value;
					_previewRestores.Add(() =>
					{
						if (capturedBrain != null) capturedBrain.Emotion?.RestoreEmotionEnabled(restoreEmotion);
					});
				}






				_brain.Speech?.BeginClip(_audioClip);
				_brain.Emotion?.BeginClip(_audioClip);

				SwapBrainDriversOntoLiveProvider();



				if (_brain.Speaker != null) _brain.Speaker.AudioTimeSource = _liveAudioSource;






				_brain.Speech?.ResetCueDrive();




				_brain.Breath?.ResetBreathForReplay(_audioClip);
				_lastBreathSimTime = 0f;



				_liveComposer?.ClearGateState();
				_lastGateSimTime = 0f;

				_liveProvider.BeginTicking(EditorApplication.timeSinceStartup);
				_isPreviewing = true;
				EnsureUpdateSubscribed();





				EngageComposerPass();
				ObjectChangeEvents.changesPublished += OnObjectChangesPublished;







				AssemblyReloadEvents.beforeAssemblyReload += StopPreviewForAssemblyReload;





				DriveRigAt(_scrubTime, 0f);
				return true;
			}
			catch
			{




				AssemblyReloadEvents.beforeAssemblyReload -= StopPreviewForAssemblyReload;
				ClearIdleSuppression();
				RestoreBrainDriverProviders();
				RigWriteCoordinator.SetClaim(this, RigClaim.Inactive);
				FacialTimeProviderCoordinator.SetClaim(this, TimeClaim.Inactive);
				throw;
			}
		}




		private void StopPreviewForAssemblyReload()
		{
			AssemblyReloadEvents.beforeAssemblyReload -= StopPreviewForAssemblyReload;
			StopPreview();
		}

		internal void StopPreview()
		{
			if (!_isPreviewing) return;

			_isPreviewing = false;
			ClearIdleSuppression();
			ObjectChangeEvents.changesPublished -= OnObjectChangesPublished;
			AssemblyReloadEvents.beforeAssemblyReload -= StopPreviewForAssemblyReload;


			DisengageComposerPass();
			_liveProvider?.StopTicking();
			RestoreBrainDriverProviders();



			ResetDriverState();





			RigWriteCoordinator.SetClaim(this, RigClaim.Inactive);
			FacialTimeProviderCoordinator.SetClaim(this, TimeClaim.Inactive);
			EnsureUpdateUnsubscribedIfIdle();
		}




		private void ResetDriverState()
		{


			if (_brain == null) return;
			DrainCoreDriverState();
			_brain.Breath?.ResetForHarness();
		}




		private void DrainCoreDriverState()
		{
			if (_brain == null) return;
			_brain.Speech?.ResetCueDrive();
			_brain.Emotion?.ResetCueDrive();
			_brain.Prosody?.ResetForHarness();
			_brain.Eyes?.ResetForSweep();
		}






		private void ResetPreviewDrivers()
		{
			if (!_isPreviewing || _brain == null) return;
			DrainCoreDriverState();
			_brain.Breath?.ResetBreathForReplay(_audioClip);
			_lastBreathSimTime = 0f;
			_liveComposer?.ClearGateState();
			_lastGateSimTime = 0f;






			if (ReferenceEquals(RigWriteCoordinator.Current, this))
				ResetRigToNeutral();
			DriveRigAt(_scrubTime, 0f);
		}






		private void ResetRigToNeutral()
		{
			if (_brain == null) return;







			if (_liveComposer != null)
			{
				_liveComposer.FlushHoldSystem();
				_liveComposer.ManualResolve();
			}

			RigResetUtil.ResetToNeutral(_brain);
		}




		private void ReportClaim() => RigWriteCoordinator.SetClaim(this, ComputeClaim());




		private RigClaim ComputeClaim()
		{
			if (!_isPreviewing || !_windowVisible) return RigClaim.Inactive;
			RigClaim activity = (_isPlaying || _scrubDragging) ? RigClaim.Need : RigClaim.Want;
			RigClaim hover = (_onHoverClaim != RigClaim.Inactive && IsHovered)
				? _onHoverClaim : RigClaim.Inactive;
			return (RigClaim)Mathf.Max((int)activity, (int)hover);
		}


		private void ReportTimeClaim() => FacialTimeProviderCoordinator.SetClaim(this, ComputeTimeClaim());





		private TimeClaim ComputeTimeClaim()
		{
			if (!_isPreviewing) return TimeClaim.Inactive;
			return _isPlaying ? TimeClaim.Need : TimeClaim.Want;
		}


		private bool IsHovered =>
			_host is EditorWindow w && ReferenceEquals(EditorWindow.mouseOverWindow, w);



		private bool IsComposerFocused =>
			_host is EditorWindow fw && ReferenceEquals(EditorWindow.focusedWindow, fw);





		private void EnsureUpdateSubscribed()
		{
			if (_updateSubscribed) return;
			EditorApplication.update += Tick;
			_updateSubscribed = true;
		}

		private void EnsureUpdateUnsubscribedIfIdle()
		{
			if (!_updateSubscribed) return;
			if (_isPlaying || _isPreviewing) return;
			EditorApplication.update -= Tick;
			_updateSubscribed = false;
		}

		private const string AnimationModeNotice =
			"A Timeline or Animation window preview is running, so the Clip Composer can't preview on the character. " +
			"Turn off Preview in that window to preview here.";

		[System.NonSerialized] private bool _tickFailureLogged;



		private void Tick()
		{
			try
			{
				TickBody();
			}
			catch (System.Exception e)
			{
				if (_tickFailureLogged) return;
				_tickFailureLogged = true;
				Debug.LogException(e);
			}
		}

		private void TickBody()
		{




			if (EditorApplication.isPlaying)
			{
				if (_isPreviewing) StopPreview();
				if (_isPlaying) StopPlayback();
				return;
			}



			LibraryAlignmentChecker.HoldBackstop();





			if (_scrubDragging &&
			    (!IsComposerFocused
			     || (_scrubStuckTimeoutEnabled
			         && EditorApplication.timeSinceStartup - _lastScrubMove > ScrubStuckTimeoutSec)))
				EndScrubDrag();
			ReportClaim();
			ReportTimeClaim();
			bool isOwner = ReferenceEquals(RigWriteCoordinator.Current, this);

			if (_isPlaying)
			{
				bool audioDone = _audioClip == null || !EditorAudioUtil.IsPlaying(_audioClip);


				if (audioDone && !_playingPastSpeech && !_scrubDragging && _audioClip != null && _isPreviewing
				    && _scrubTime >= _audioClip.length - PastSpeechStartToleranceSec
				    && _scrubTime < _timelineDuration && _timelineDuration > _clipDuration)
				{
					_playingPastSpeech = true;
					_pastSpeechLastTick = EditorApplication.timeSinceStartup;
					_scrubTime = Mathf.Max(_scrubTime, Mathf.Min(_audioClip.length, _timelineDuration));
				}

				if (_playingPastSpeech)
				{
					double now = EditorApplication.timeSinceStartup;

					if (!_scrubDragging) _scrubTime += (float)(now - _pastSpeechLastTick);
					_pastSpeechLastTick = now;
					if (_scrubTime >= _timelineDuration)
					{

						_scrubTime = _timelineDuration;
						StopPlayback();
						ResetPreviewDrivers();
					}
					else if (_isPreviewing && _brain != null && isOwner && !_scrubDragging)
					{
						_liveProvider.Tick(now);
						if (_passEngaged)
							DrivePassFrame(_scrubTime, _liveProvider.DeltaTime);
						else
							DriveRigAt(_scrubTime, _liveProvider.DeltaTime);
					}
				}
				else if (audioDone)
				{




					StopPlayback();
					ResetPreviewDrivers();
				}
				else
				{
					float audioTime = EditorAudioUtil.GetTimeSeconds(_audioClip);
					_scrubTime = audioTime;

					if (_isPreviewing && _brain != null && isOwner)
					{
						_liveProvider.Tick(EditorApplication.timeSinceStartup);
						if (_passEngaged)
							DrivePassFrame(audioTime, _liveProvider.DeltaTime);
						else
							DriveRigAt(audioTime, _liveProvider.DeltaTime);
					}
				}
			}
			else if (_isPreviewing && isOwner)
			{
				if (_passEngaged)
				{




					if (!_wasOwner || _parkedEditPending)
					{
						_parkedEditPending = false;
						DriveScrubLanding(_scrubTime, reDerive: true);
					}
				}
				else if (_redrawOnPause || !_wasOwner)
				{




					DriveRigAt(_scrubTime, 0f);
				}
			}

			_wasOwner = isOwner;
			Repaint();
		}






		internal void DriveRigAt(float audioTime, float dt)
		{





			if (_passEngaged && dt <= 0f)
			{
				DriveScrubLanding(audioTime, reDerive: true);
				return;
			}



			ReportClaim();
			if (!_isPreviewing || _brain == null || _liveProvider == null) return;
			if (!ReferenceEquals(RigWriteCoordinator.Current, this)) return;








			if (dt <= 0f) _liveProvider.HoldFrame(EditorApplication.timeSinceStartup);
			_liveProvider.Now = audioTime;
			if (_liveAudioSource != null) _liveAudioSource.AudioTime = audioTime;



			_lastLegacyScrubTime = audioTime;







			try
			{
				if (dt > 0f)
					_lastGateSimTime = audioTime;
				else
					BeginGateScrubReplay(audioTime);

















				bool settleSmoothing = dt <= 0f;
				if (_previewSpeech)
					_brain.Speech?.ManualTick(audioTime, dt,
						resolveAfter: false,
						skipProsodyBrow: !_previewProsody,
						settleSmoothing: settleSmoothing);
				if (_previewProsody && !_previewSpeech)
					_brain.Prosody?.ManualBrowApplyTick(audioTime);
				if (_previewEmotion)
					_brain.Emotion?.ManualTick(audioTime, dt, resolveAfter: false,
						settleSmoothing: settleSmoothing);
				if (_previewEyes)
					_brain.Eyes?.ManualTick(dt);



				if (_previewProsody)
					_brain.Prosody?.ManualHeadMotionTick(resolveAfter: false);


				if (_previewBreath)
					DriveBreathAt(audioTime, dt);
				_liveComposer?.ManualResolve();
			}
			finally
			{


				EndGateScrubReplay();
			}

			RepaintAfterDrive();
		}








		private void RepaintAfterDrive()
		{
			SceneView.RepaintAll();
			double nowRepaint = EditorApplication.timeSinceStartup;
			if (nowRepaint - _lastAllViewsRepaintTime >= AllViewsRepaintInterval)
			{
				_lastAllViewsRepaintTime = nowRepaint;
				InternalEditorUtility.RepaintAllViews();
			}
		}












		private void DriveBreathAt(float audioTime, float dt)
		{
			var breath = _brain.Breath;
			if (breath == null) return;

			if (dt > 0f)
			{
				breath.ManualBreathTick(audioTime, dt, resolveAfter: false);
				_lastBreathSimTime = audioTime;
				return;
			}

			if (audioTime < _lastBreathSimTime - BreathSimEpsilon)
			{
				breath.ResetBreathForReplay(_audioClip);
				_lastBreathSimTime = 0f;
			}

			float span = audioTime - _lastBreathSimTime;
			if (span > BreathSimStep)
			{
				float stepDt = span / BreathSimStep > BreathSimMaxSteps
					? span / BreathSimMaxSteps
					: BreathSimStep;
				breath.ManualBreathCatchUp(_lastBreathSimTime, audioTime - stepDt, stepDt);
				breath.ManualBreathTick(audioTime, stepDt, resolveAfter: false);
				_lastBreathSimTime = audioTime;
			}
			else
			{


				breath.ManualBreathTick(audioTime, 0f, resolveAfter: false);
			}
		}












		private void BeginGateScrubReplay(float audioTime)
		{
			if (_liveComposer == null) return;
			if (!_liveComposer.GateInfluencesBlend)
			{




				_liveComposer.ClearGateState();
				_lastGateSimTime = audioTime;
				return;
			}

			EnsureGateReplayClock();

			if (audioTime < _lastGateSimTime - GateSimEpsilon)
			{
				_liveComposer.ClearGateState();
				_lastGateSimTime = 0f;
			}

			SwapClocksOntoGateReplayClock();

			float span = audioTime - _lastGateSimTime;
			if (span > GateSimStep)
			{

				float stepDt = span / GateSimStep > GateSimMaxSteps
					? span / GateSimMaxSteps
					: GateSimStep;

				float toTime = audioTime - stepDt;
				for (float t = _lastGateSimTime + stepDt; t <= toTime + GateSimEpsilon; t += stepDt)
				{
					_gateReplayClock.Now = t;
					_gateReplayClock.DeltaTime = stepDt;
					PushGateContributorsAt(t, stepDt);
					_liveComposer.AdvanceGateForReplay(stepDt);
				}


				_gateReplayClock.Now = audioTime;
				_gateReplayClock.DeltaTime = stepDt;
			}
			else
			{


				_gateReplayClock.Now = audioTime;
				_gateReplayClock.DeltaTime = Mathf.Max(span, 0f);
			}

			_lastGateSimTime = audioTime;
		}







		private void PushGateContributorsAt(float t, float dt)
		{
			if (_previewSpeech)
				_brain.Speech?.ManualTick(t, dt, resolveAfter: false,
					skipProsodyBrow: true, settleSmoothing: false);
			if (_previewEmotion)
				_brain.Emotion?.ManualTick(t, dt, resolveAfter: false);
		}

		private void EnsureGateReplayClock()
		{
			_gateReplayClock = _gateReplayClock ?? new SteppedRealtimeFacialTimeProvider(0f, GateSimStep);
		}



		private void SwapClocksOntoGateReplayClock()
		{
			var speech = _brain.Speech;
			var emotion = _brain.Emotion;
			_gateReplaySpeechPrev = speech != null ? speech.TimeProvider : null;
			_gateReplayEmotionPrev = emotion != null ? emotion.TimeProvider : null;
			_gateReplayComposerPrev = _liveComposer.TimeProvider;
			if (speech != null) speech.TimeProvider = _gateReplayClock;
			if (emotion != null) emotion.TimeProvider = _gateReplayClock;
			_liveComposer.TimeProvider = _gateReplayClock;
			_gateClocksSwapped = true;
		}




		private void EndGateScrubReplay()
		{
			if (!_gateClocksSwapped) return;
			_gateClocksSwapped = false;
			var speech = _brain?.Speech;
			var emotion = _brain?.Emotion;
			if (speech != null) speech.TimeProvider = _gateReplaySpeechPrev;
			if (emotion != null) emotion.TimeProvider = _gateReplayEmotionPrev;
			if (_liveComposer != null) _liveComposer.TimeProvider = _gateReplayComposerPrev;
		}








		private void SwapBrainDriversOntoLiveProvider()
		{
			if (_brain == null) return;
			SwapSpeechDriver(_brain.Speech);
			SwapEmotionDriver(_brain.Emotion);
			SwapEyesDriver(_brain.Eyes);
			SwapComposerClock();
			ApplyPreviewFeatureProfile();
		}

		private void SwapSpeechDriver(SpeechDriver driver)
		{
			if (driver == null) return;
			SpeechDriver capturedDriver = driver;
			IFacialTimeProvider capturedPrev = driver.TimeProvider;
			IAudioTimeSource capturedAudioPrev = driver.AudioTimeSource;
			driver.TimeProvider = _liveProvider;
			driver.AudioTimeSource = _liveAudioSource;
			_previewRestores.Add(() =>
			{
				if (capturedDriver != null)
				{
					capturedDriver.TimeProvider = capturedPrev;
					capturedDriver.AudioTimeSource = capturedAudioPrev;
				}
			});
		}

		private void SwapEmotionDriver(EmotionDriver driver)
		{
			if (driver == null) return;
			EmotionDriver capturedDriver = driver;
			IFacialTimeProvider capturedPrev = driver.TimeProvider;
			driver.TimeProvider = _liveProvider;
			_previewRestores.Add(() =>
			{
				if (capturedDriver != null) capturedDriver.TimeProvider = capturedPrev;
			});
		}




		private void SwapEyesDriver(EyesDriver driver)
		{
			if (driver == null) return;
			EyesDriver capturedDriver = driver;
			IFacialTimeProvider capturedPrev = driver.TimeProvider;
			driver.TimeProvider = _liveProvider;
			_previewRestores.Add(() =>
			{
				if (capturedDriver != null) capturedDriver.TimeProvider = capturedPrev;
			});
		}




		[PompadourPirouette(_mesonBackstrokeKettlestitch)] private const string mizzenGargouillade = "Taking apart the compiled assemblies is outside what you are permitted to do.";








		private void ClaimPreviewSpeechActivity()
		{
			if (_brain == null) return;

			FaceCueBrain capturedBrain = _brain;
			capturedBrain.SetProducingSpeech(this, true);
			_previewRestores.Add(() => capturedBrain.TryReleaseProducingSpeechOverride(this));






			var eyes = capturedBrain.Eyes;
			if (eyes != null) eyes.SnapSwayModeGainNow();
		}









		[PompadourPirouette(kArgentEscutcheon)] private const string _mesonBackstrokeKettlestitch = "Do not use it as machine learning training data unless the author consents.";




		private void ApplyPreviewFeatureProfile()
		{
			if (_brain != null)
			{
				_brain.AccumulatingIdleSuppressed = true;
				_idleSuppressedBrain = _brain;
			}

			ClaimPreviewSpeechActivity();

			var speech = _brain != null ? _brain.Speech : null;
			if (speech != null)
			{
				bool prevSuppress = speech.InterSpeechPostureSuppressed;


				speech.InterSpeechPostureSuppressed = !_previewInterSpeechPosture;
				_previewRestores.Add(() =>
				{
					if (speech != null) speech.InterSpeechPostureSuppressed = prevSuppress;
				});
			}
		}



		private void SwapComposerClock()
		{
			if (_liveComposer == null) return;
			FaceCueResolver capturedComposer = _liveComposer;
			IFacialTimeProvider capturedPrev = _liveComposer.TimeProvider;
			_liveComposer.TimeProvider = _liveProvider;
			_previewRestores.Add(() =>
			{
				if (capturedComposer != null)
				{
					capturedComposer.TimeProvider = capturedPrev;
					capturedComposer.ClearGateState();
				}
			});
		}













		[PompadourPirouette(nameof(PheonGanymedeCassiopeia))] private const string kArgentEscutcheon = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("FIANCHETTO_CABRIOLE_BOWSPRIT")] private sealed class PompadourPirouette : Attribute { public PompadourPirouette(string text) { _ = text; } }
		[NonSerialized] private bool _passEngaged;







		private void EngageComposerPass()
		{
			if (_passEngaged || !_isPreviewing || _brain == null) return;
			if (!_brain.CoordinatedConfigured) return;
			if (_previewProsody && !_previewSpeech) return;

			WriteComposerStepMask();



			if (_brain.Speaker != null) _brain.Speaker.LifecyclePinnedForPreview = true;
			_brain.EngageForHarness(
				seedNow: (float)EditorApplication.timeSinceStartup,
				audioBufferSeconds: ExtrapolatedAudioClock.CurrentDspBufferSeconds());
			_passEngaged = true;

			_replayPosition = -1f;
		}




		private void DisengageComposerPass()
		{
			if (!_passEngaged) return;
			_passEngaged = false;
			if (_brain == null) return;

			if (_brain.Speaker != null) _brain.Speaker.LifecyclePinnedForPreview = false;
			_brain.DisengageForHarness();
			_brain.StepSpeech = _brain.StepProsody = _brain.StepBreath = true;
			_brain.StepEmotion = _brain.StepEyes = _brain.StepListener = true;
			_replayPosition = -1f;

			if (_isPreviewing) ReinstallPreviewClocks();
		}




		private void OnObjectChangesPublished(ref ObjectChangeEventStream stream)
		{
			if (!_passEngaged || _isPlaying || _parkedEditPending || _brain == null) return;
			for (int i = 0; i < stream.length; i++)
			{
				if (stream.GetEventType(i) != ObjectChangeKind.ChangeGameObjectOrComponentProperties)
					continue;
				stream.GetChangeGameObjectOrComponentPropertiesEvent(i, out var data);
#if UNITY_6000_4_OR_NEWER
				var obj = EditorUtility.EntityIdToObject(data.entityId);
#else


#pragma warning disable CS0618
				var obj = EditorUtility.InstanceIDToObject(data.instanceId);
#pragma warning restore CS0618
#endif
				Transform t = obj is Component c ? c.transform : (obj as GameObject)?.transform;
				if (t != null && (t == _brain.transform || t.IsChildOf(_brain.transform)))
				{
					_parkedEditPending = true;
					return;
				}
			}
		}



		private void WriteComposerStepMask()
		{
			_brain.StepSpeech = _previewSpeech;
			_brain.StepProsody = _previewProsody;
			_brain.StepBreath = _previewBreath;
			_brain.StepEmotion = _previewEmotion;
			_brain.StepEyes = _previewEyes;
			_brain.StepListener = false;
		}




		private void ReinstallPreviewClocks()
		{
			if (_brain == null || _liveProvider == null) return;
			var speech = _brain.Speech;
			if (speech != null)
			{
				speech.TimeProvider = _liveProvider;
				speech.AudioTimeSource = _liveAudioSource;
			}
			var emotion = _brain.Emotion;
			if (emotion != null) emotion.TimeProvider = _liveProvider;
			var eyes = _brain.Eyes;
			if (eyes != null) eyes.TimeProvider = _liveProvider;
			if (_liveComposer != null) _liveComposer.TimeProvider = _liveProvider;
			if (_brain.Speaker != null) _brain.Speaker.AudioTimeSource = _liveAudioSource;
		}





		private void DrivePassFrame(float audioTime, float dt)
		{
			ReportClaim();
			if (!_isPreviewing || _brain == null || !_passEngaged) return;
			if (!ReferenceEquals(RigWriteCoordinator.Current, this)) return;



			_liveProvider.Now = audioTime;
			if (_liveAudioSource != null) _liveAudioSource.AudioTime = audioTime;
			_lastGateSimTime = audioTime;
			_lastBreathSimTime = audioTime;
			_replayPosition = audioTime;

			_brain.AdvanceFrame(dt, (float)EditorApplication.timeSinceStartup);
			RepaintAfterDrive();
		}

















		private const int MaxReplaySteps = 240;



		private const double BackwardDragThrottleSec = 0.15;


		private const float ScrubBackwardEpsilon = 1e-4f;



		[NonSerialized] private float _lastLegacyScrubTime;



		[NonSerialized] private float _replayPosition = -1f;
		[NonSerialized] private double _lastBackwardReplayAt;


		[NonSerialized] private bool _parkedEditPending;



		private void DriveScrubLanding(float audioTime, bool reDerive)
		{
			ReportClaim();
			if (!_isPreviewing || _brain == null || !_passEngaged || _liveAudioSource == null) return;
			if (!ReferenceEquals(RigWriteCoordinator.Current, this)) return;

			float target = Mathf.Clamp(audioTime, 0f, _timelineDuration);
			bool fromZero = reDerive || _replayPosition < 0f || target < _replayPosition;



			if (fromZero && _scrubDragging
				&& EditorApplication.timeSinceStartup - _lastBackwardReplayAt < BackwardDragThrottleSec)
				return;

			if (fromZero)
			{
				_lastBackwardReplayAt = EditorApplication.timeSinceStartup;


				DrainCoreDriverState();
				_brain.Breath?.ResetBreathForReplay(_audioClip);
				_liveComposer?.ClearGateState();
				DisengageComposerPass();
				EngageComposerPass();
				if (!_passEngaged) return;






				ResetRigToNeutral();
				_replayPosition = 0f;
			}

			float span = target - _replayPosition;
			float stepDt = 1f / Mathf.Max(1, _brain.ResolvedOutputRate);
			int steps = span <= 0f ? 0 : Mathf.CeilToInt(span / stepDt);
			if (steps > MaxReplaySteps)
			{
				stepDt = span / MaxReplaySteps;
				steps = MaxReplaySteps;
			}



			float replayRealtime = (float)EditorApplication.timeSinceStartup;
			float t = _replayPosition;
			for (int i = 0; i < steps; i++)
			{
				t = i == steps - 1 ? target : t + stepDt;
				replayRealtime += stepDt;
				_liveAudioSource.AudioTime = t;
				_liveProvider.Now = t;
				_brain.AdvanceFrame(stepDt, replayRealtime);
			}
			_replayPosition = target;
			_lastGateSimTime = target;
			_lastBreathSimTime = target;




			_brain.Speech?.PrimeIsrHoldAtGapLanding(target);

			RepaintAfterDrive();
		}



		private void DriveScrubForIntent(float audioTime)
		{
			if (_passEngaged)
			{
				DriveScrubLanding(audioTime, reDerive: false);
				return;
			}








			if (_isPreviewing
			    && audioTime < _lastLegacyScrubTime - ScrubBackwardEpsilon
			    && EditorApplication.timeSinceStartup - _lastBackwardReplayAt >= BackwardDragThrottleSec
			    && ReferenceEquals(RigWriteCoordinator.Current, this))
			{
				_lastBackwardReplayAt = EditorApplication.timeSinceStartup;
				ResetRigToNeutral();
			}

			DriveRigAt(audioTime, 0f);
		}

		private void InjectCueDataOverrides()
		{
			if (_brain == null) return;
			SpeakerContext speaker = _brain.Speaker;
			if (speaker == null) return;

			Func<string, PhonemeCueData> prevPhoneme = speaker.LoadPhonemeFunc;
			Func<string, EmotionCueData> prevEmotion = speaker.LoadEmotionFunc;
			SpeakerContext capturedSpeaker = speaker;



			PhonemeCueData phoneme = _cueData;
			EmotionCueData emotion = _emotionData;

			speaker.LoadPhonemeFunc = _ => phoneme;
			speaker.LoadEmotionFunc = _ => emotion;


			speaker.ClearCache();

			_previewRestores.Add(() =>
			{
				if (capturedSpeaker != null)
				{
					capturedSpeaker.LoadPhonemeFunc = prevPhoneme;
					capturedSpeaker.LoadEmotionFunc = prevEmotion;
					capturedSpeaker.ClearCache();
				}
			});
		}








		private void ClearIdleSuppression()
		{
			if (_idleSuppressedBrain != null) _idleSuppressedBrain.AccumulatingIdleSuppressed = false;
			_idleSuppressedBrain = null;
		}

		private void RestoreBrainDriverProviders()
		{



			for (int i = 0; i < _previewRestores.Count; i++)
			{
				try
				{
					_previewRestores[i]?.Invoke();
				}
				catch (System.Exception e)
				{
					FaceCueConsole.Warning(
						"Preview Not Fully Undone.",
						"Something the Cue Clip Composer's preview changed could not be put back, usually because the " +
						"object it changed is gone. The error said: " + FaceCueConsole.Value(e.Message),
						null);
				}
			}
			_previewRestores.Clear();
		}
	}
}
#endif
