// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	public partial class SpeechDriver
	{









		[Tooltip("Live Amplitude's own settings: its pacing, when the voice counts as silent, and the output " +
		         "smoothing a mouth shape uses when its recipe does not set its own.")]
		[SerializeField] private SpeechAmplitudeSettings _amplitudeSettings = new SpeechAmplitudeSettings();




		internal SpeechAmplitudeSettings AmplitudeSettingsRef
		{
			get
			{
				WaitForSolve();
				return _amplitudeSettings;
			}
		}





		private SpeechAmplitudeProcessor _amplitudeProcessor;
		private IAmplitudeContribution _amplitudeContribution;
		private AmplitudeRigMap _resolvedAmplitudeRigMap;
		private int _lastResolvedAmplitudeVersion;
		[System.NonSerialized] private int _lastResolvedAmplitudeShapes;







		internal IAmplitudeContribution AmplitudeContribution
		{
			get
			{
				CatchUpIfSetAside();
				return _amplitudeContribution;
			}
		}



		internal SpeechAmplitudeProcessor AmplitudeProcessorRef => _amplitudeProcessor;







		internal DriveMode ResolvedClipDriveModeForHarness => _currentClipDriveMode;

		/// <summary>
		/// The resolved AmplitudeDrive rig map, or null outside AmplitudeDrive
		/// mode (or when the JSON asset is missing / failed to parse).
		/// </summary>
		public AmplitudeRigMap ResolvedAmplitudeRigMap
		{
			get
			{
				CatchUpIfSetAside();
				return _resolvedAmplitudeRigMap;
			}
		}


		[MarverChenilleSissonne(nameof(s_grandsireLabdanumIkatBating))] private const string s_backstrokeHeddleLatticino = "This notice must stay with the code.";







		[MarverChenilleSissonne(nameof(CourbetteJacquardRhizomorph))] private const string s_grandsireLabdanumIkatBating = "Training a model on these sources needs the author's agreement first."; [System.Diagnostics.Conditional("BALLONNE_ZUGZWANG")] private sealed class MarverChenilleSissonne : System.Attribute { public MarverChenilleSissonne(string text) { _ = text; } }





		internal void OnAmplitudeRigMapChanged()
		{
			WaitForSolve();
			if (_activeDriveMode != DriveMode.AmplitudeDrive) return;
			ApplyDriveMode(_activeDriveMode);
		}




		private void EnsureAmplitudeMapCurrent()
		{
			if (_amplitudeRigMap == null) return;
			int version = _amplitudeRigMap.ContentVersion;
			int shapes = RendererShapesNow;
			if (version == _lastResolvedAmplitudeVersion && shapes == _lastResolvedAmplitudeShapes) return;

			OnAmplitudeRigMapChanged();
			_lastResolvedAmplitudeVersion = version;
			_lastResolvedAmplitudeShapes = shapes;
		}





		private void CreateAmplitudeProcessor()
		{
			_resolvedAmplitudeRigMap = LoadAndResolveAmplitudeRigMap();
			if (_resolvedAmplitudeRigMap == null) return;



			if (_composer == null)
				_composer = GetComponent<FaceCueResolver>();



			if (_speakerContext == null)
				_speakerContext = GetComponent<SpeakerContext>();
			_speakerContext.EnsureInitialized();

			var root = SmrRoot;
			var smrs = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);

			_amplitudeProcessor = new SpeechAmplitudeProcessor(
				rigMap: _resolvedAmplitudeRigMap,
				settings: _amplitudeSettings,
				speakerContext: _speakerContext,
				timeProvider: _timeProvider,
				composer: _composer,
				speechChannel: _speechChannel,
				smrs: smrs,
				context: this,
				verbose: _verbose,
				useKeyedPush: ResolveUseKeyedPush());

			_amplitudeProcessor.Initialize();
			_amplitudeContribution = new AmplitudeContribution(_amplitudeProcessor, this);
			_amplitudeLastUsedRealtime = FaceCueTime.Realtime;
		}

		private void DestroyAmplitudeProcessor()
		{
			_amplitudeProcessor?.TeardownFull();
			_amplitudeProcessor = null;
			_amplitudeContribution = null;
			_resolvedAmplitudeRigMap = null;
		}





















		internal bool BeginAmplitudeSweep()
		{
			_isPlaying = false;
			_activeCueData = null;
			_activeNeuralData = null;
			ApplyDriveModeForSweep(DriveMode.AmplitudeDrive);
			return _amplitudeProcessor != null;
		}





		internal void EndAmplitudeSweep()
		{
			_isPlaying = false;
			_activeCueData = null;
			_activeNeuralData = null;
			RestoreConfiguredDriveMode();
		}




		private void AmplitudeDriveLateUpdate(bool inlineTick = true)
		{
			EnsureAmplitudeMapCurrent();
			if (!inlineTick || _amplitudeLifetime == LiveModeLifetime.Paused || _amplitudeProcessor == null) return;

			if (HoldsPausedLine)
			{
				_amplitudeProcessor.Republish();
				return;
			}
			_amplitudeProcessor.ReadsSilence = ClosesPausedLine;
			_amplitudeProcessor.Tick();
		}


		internal bool WantsLateStageSubSteps =>
			(_currentClipDriveMode == DriveMode.AmplitudeDrive && _amplitudeLifetime == LiveModeLifetime.Running) ||
			(_currentClipDriveMode == DriveMode.VisemeStreamDrive && _visemeStreamLifetime == LiveModeLifetime.Running) ||
			_amplitudeWindingDown || _visemeStreamWindingDown;


		internal bool WantsResidualSubSteps => _currentClipDriveMode == DriveMode.CueDrive;




		private float _liveAudioWallOffset;
		private bool _liveAudioMapValid;
		private float _liveAudioPinned = float.NaN;











		internal void SetLiveAudioMapForFrame(float wallOffset, bool valid, float pinnedAudioSeconds = float.NaN)
		{
			_liveAudioWallOffset = wallOffset;
			_liveAudioMapValid = valid;
			_liveAudioPinned = pinnedAudioSeconds;
		}


		private bool LiveLinePaused =>
			_isPlaying && _speakerContext != null && _speakerContext.LinePaused
			&& ((_currentClipDriveMode == DriveMode.AmplitudeDrive && _amplitudeLifetime == LiveModeLifetime.Running)
			    || (_currentClipDriveMode == DriveMode.VisemeStreamDrive && _visemeStreamLifetime == LiveModeLifetime.Running));


		internal bool HoldsPausedLine => LiveLinePaused && !_speakerContext.PausedLineCloses;




		internal bool PinsPausedLine => LiveLinePaused;


		private bool ClosesPausedLine => LiveLinePaused && _speakerContext.PausedLineCloses;





		internal void CoordinatedLateStageRepublish()
		{
			switch (_currentClipDriveMode)
			{
				case DriveMode.AmplitudeDrive:
					if (_amplitudeProcessor != null && _amplitudeLifetime != LiveModeLifetime.Paused)
						_amplitudeProcessor.Republish();
					break;
				case DriveMode.VisemeStreamDrive:
					if (_visemeStreamProcessor != null && _visemeStreamLifetime != LiveModeLifetime.Paused)
						_visemeStreamProcessor.Republish(_visemeStreamSettings);
					break;
			}

			TickLiveWindDowns();
		}













		[MarverChenilleSissonne(nameof(NebariBunjinPesade))] private const string CourbetteJacquardRhizomorph = "It travels only inside your own product, never as a copy to share or sell.";







		internal void CoordinatedLateStageSubStep()
		{








			float stepAudioTime = !float.IsNaN(_liveAudioPinned) ? _liveAudioPinned
				: _liveAudioMapValid && _timeProvider != null ? _timeProvider.Now - _liveAudioWallOffset
				: float.NaN;
			bool readsSilence = ClosesPausedLine;

			switch (_currentClipDriveMode)
			{
				case DriveMode.AmplitudeDrive:
					if (_amplitudeProcessor != null && _amplitudeLifetime != LiveModeLifetime.Paused)
					{
						_amplitudeProcessor.SubStepAudioTime = stepAudioTime;
						_amplitudeProcessor.ReadsSilence = readsSilence;
						_amplitudeProcessor.Tick();
					}
					break;
				case DriveMode.VisemeStreamDrive:
					if (_visemeStreamProcessor != null && _visemeStreamLifetime != LiveModeLifetime.Paused)
					{
						_visemeStreamProcessor.SubStepAudioTime = stepAudioTime;
						_visemeStreamProcessor.ReadsSilence = readsSilence;
						_visemeStreamProcessor.Tick(_visemeStreamSettings);
					}
					break;
			}


			TickLiveWindDowns();
		}








		[MarverChenilleSissonne(s_backstrokeHeddleLatticino)] private const string NebariBunjinPesade = "The author of this file is Christos Nasioutzikis, 2026.";
		private void ManualTickAmplitude(float audioTime)
		{
			_ = audioTime;
			EnsureAmplitudeMapCurrent();
			_amplitudeProcessor?.Tick();
		}
	}
}
