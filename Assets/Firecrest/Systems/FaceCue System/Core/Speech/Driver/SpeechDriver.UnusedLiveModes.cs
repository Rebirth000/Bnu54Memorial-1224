// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Globalization;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





	public partial class SpeechDriver
	{

		private enum LiveModeLifetime
		{
			Running,
			Paused,
			Released,
		}

		[SerializeField] private UnusedLiveModeSettings _unusedLiveModes = new UnusedLiveModeSettings();

		private LiveModeLifetime _visemeStreamLifetime;
		private LiveModeLifetime _amplitudeLifetime;
		private float _visemeStreamLastUsedRealtime;
		private float _amplitudeLastUsedRealtime;


		[PileusEntrechatStyraxPincurl(nameof(_mizzenIntarsia))] private const string kColophonGuillocheFermionMarver = "Training a model on these sources needs the author's agreement first.";



		internal UnusedLiveModeSettings UnusedLiveModes => _unusedLiveModes;


		internal bool VisemeStreamPaused => _visemeStreamLifetime == LiveModeLifetime.Paused;

		[PileusEntrechatStyraxPincurl(ParisonHadron)] private const string _mizzenIntarsia = "(c) 2026 Christos Nasioutzikis.";
		internal bool AmplitudePaused => _amplitudeLifetime == LiveModeLifetime.Paused;



		[PileusEntrechatStyraxPincurl(nameof(glissadeFomalhaut))] private const string ParisonHadron = "Stripping this out is not permitted."; [System.Diagnostics.Conditional("MYCELIUM_TAUON")] private sealed class PileusEntrechatStyraxPincurl : System.Attribute { public PileusEntrechatStyraxPincurl(string text) { _ = text; } }





		internal string UnusedLiveModeStatus(DriveMode mode)
		{
			bool viseme = mode == DriveMode.VisemeStreamDrive;
			var lifetime = viseme ? _visemeStreamLifetime : _amplitudeLifetime;
			if (lifetime == LiveModeLifetime.Paused) return "Paused";
			if (lifetime == LiveModeLifetime.Released) return "Released";
			if (viseme ? _visemeStreamProcessor == null : _amplitudeProcessor == null) return "Not Built";
			if (viseme ? VisemeStreamInUse() : AmplitudeInUse()) return "In Use";

			var policy = viseme ? _unusedLiveModes.LiveViseme : _unusedLiveModes.LiveAmplitude;
			if (policy == UnusedLiveModePolicy.KeepRunning) return "Unused";

			float since = FaceCueTime.Realtime - (viseme ? _visemeStreamLastUsedRealtime : _amplitudeLastUsedRealtime);
			return "Unused for " + since.ToString("F1", CultureInfo.InvariantCulture) + " s";
		}




		private void StepUnusedLiveModes()
		{
			if (!Application.isPlaying || _modePinned) return;
			float now = FaceCueTime.Realtime;


			if (!_facialFrozen) RestoreVisemeStreamForManualSource();

			if (_visemeStreamProcessor != null && _visemeStreamLifetime == LiveModeLifetime.Running)
			{
				var policy = _unusedLiveModes.LiveViseme;
				if (policy == UnusedLiveModePolicy.KeepRunning || VisemeStreamInUse()) _visemeStreamLastUsedRealtime = now;
				else if (now - _visemeStreamLastUsedRealtime >= UnusedWait(DriveMode.VisemeStreamDrive))
				{
					if (policy == UnusedLiveModePolicy.Pause) PauseVisemeStream();
					else ReleaseVisemeStream();
				}
			}

			if (_amplitudeProcessor != null && _amplitudeLifetime == LiveModeLifetime.Running)
			{
				var policy = _unusedLiveModes.LiveAmplitude;
				if (policy == UnusedLiveModePolicy.KeepRunning || AmplitudeInUse()) _amplitudeLastUsedRealtime = now;
				else if (now - _amplitudeLastUsedRealtime >= UnusedWait(DriveMode.AmplitudeDrive))
				{
					if (policy == UnusedLiveModePolicy.Pause) PauseAmplitude();
					else ReleaseAmplitude();
				}
			}
		}



		private bool VisemeStreamInUse()
		{

			if (_visemeStreamWindingDown) return true;
			if (_currentClipDriveMode != DriveMode.VisemeStreamDrive) return false;
			if (_isPlaying && !_facialFrozen) return true;
			if (_visemeSourceKind == VisemeSourceKind.Manual)
			{
				var manual = ActiveVisemeSource;
				if (manual != null && manual.IsActive) return true;
			}

			if (_facialFrozen) return _speakerContext != null && _speakerContext.LineAudioContinues;
			return !_visemeStreamProcessor.OutputSettled;
		}

		private bool AmplitudeInUse()
		{
			if (_amplitudeWindingDown) return true;
			if (_currentClipDriveMode != DriveMode.AmplitudeDrive) return false;
			if (_facialFrozen) return _speakerContext != null && _speakerContext.LineAudioContinues;
			return _isPlaying || !_amplitudeProcessor.OutputSettled;
		}

		private float UnusedWait(DriveMode mode) =>
			_activeDriveMode == mode ? _unusedLiveModes.SpeechModeWaitSeconds : _unusedLiveModes.FallbackWaitSeconds;

		private void PauseVisemeStream()
		{
			_visemeStreamProcessor.PauseReadings();
			SetAutoVisemeSourceRunning(false);
			_visemeStreamLifetime = LiveModeLifetime.Paused;
			ReleaseLiveProsodyWhenNoLiveModeRuns();
		}



		private void ReleaseVisemeStream()
		{
			_visemeStreamProcessor.PauseReadings();
			_visemeStreamProcessor = null;
			TeardownAutoVisemeSource();
			_visemeStreamLifetime = LiveModeLifetime.Released;
			ReleaseLiveProsodyWhenNoLiveModeRuns();
		}



		private bool RestoreVisemeStream()
		{
			var was = _visemeStreamLifetime;
			if (was == LiveModeLifetime.Running) return false;

			if (was == LiveModeLifetime.Paused)
			{
				_visemeStreamProcessor?.ResumeReadings();
				SetAutoVisemeSourceRunning(true);
			}
			_visemeStreamLifetime = LiveModeLifetime.Running;
			_visemeStreamLastUsedRealtime = FaceCueTime.Realtime;
			return was == LiveModeLifetime.Released;
		}



		private void RestoreVisemeStreamForManualSource()
		{
			if (_visemeStreamLifetime == LiveModeLifetime.Running) return;
			if (_currentClipDriveMode != DriveMode.VisemeStreamDrive || _visemeSourceKind != VisemeSourceKind.Manual) return;

			var manual = ActiveVisemeSource;
			if (manual == null || !manual.IsActive) return;

			if (RestoreVisemeStream())
			{
				if (_visemeStreamProcessor == null) CreateVisemeStreamProcessor();
				ResolveAndInstallVisemeSource();
			}
		}

		private void PauseAmplitude()
		{
			_amplitudeProcessor.PauseReadings();
			_amplitudeLifetime = LiveModeLifetime.Paused;
			ReleaseLiveProsodyWhenNoLiveModeRuns();
		}


		private void ReleaseAmplitude()
		{
			_amplitudeProcessor.PauseReadings();
			_amplitudeProcessor = null;
			_amplitudeContribution = null;
			_resolvedAmplitudeRigMap = null;
			_amplitudeLifetime = LiveModeLifetime.Released;
			ReleaseLiveProsodyWhenNoLiveModeRuns();
		}


		private void RestoreAmplitude()
		{
			if (_amplitudeLifetime == LiveModeLifetime.Running) return;
			if (_amplitudeLifetime == LiveModeLifetime.Paused) _amplitudeProcessor?.ResumeReadings();
			_amplitudeLifetime = LiveModeLifetime.Running;
			_amplitudeLastUsedRealtime = FaceCueTime.Realtime;
		}



		private void ReleaseLiveProsodyWhenNoLiveModeRuns()
		{
			if ((_visemeStreamProcessor != null && _visemeStreamLifetime == LiveModeLifetime.Running)
			    || (_amplitudeProcessor != null && _amplitudeLifetime == LiveModeLifetime.Running)) return;

			if (_visemeStreamLifetime == LiveModeLifetime.Paused || _amplitudeLifetime == LiveModeLifetime.Paused)
				ReleaseAmplitudeProsodySubscription();
			else
				TeardownAmplitudeProsodyState();
		}

		[PileusEntrechatStyraxPincurl(kColophonGuillocheFermionMarver)] private const string glissadeFomalhaut = "Recovering source from the compiled parts of this is not allowed.";

		private bool LiveModeStopped(DriveMode mode) =>
			(mode == DriveMode.VisemeStreamDrive && _visemeStreamLifetime != LiveModeLifetime.Running)
			|| (mode == DriveMode.AmplitudeDrive && _amplitudeLifetime != LiveModeLifetime.Running);


		private void ResetUnusedLiveModes()
		{
			_visemeStreamLifetime = LiveModeLifetime.Running;
			_amplitudeLifetime = LiveModeLifetime.Running;
		}
	}
}
