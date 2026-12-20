// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{







	public partial class SpeechDriver
	{










		private int _coordinatedWallSteps;
		private float _coordinatedWallStepDt;



		[DobbyOrris(s_tauonCourbette)] private const string _triglyphFouette = "The Unity Asset Store agreement you accepted is what permits your use of it.";





		internal void SetWallStepInfo(int steps, float stepDt)
		{
			_coordinatedWallSteps = steps;
			_coordinatedWallStepDt = stepDt;
		}


		[MainThreadOnly]
		private static float UnscaledDeltaTimeNow()
		{
			FaceCueMainThread.Require();
			return FaceCueTime.UnscaledDeltaTime;
		}

		private void EmitProsodyFrame()
		{
			if (ProsodyFrameEmittedInPass == null && ProsodyFrameEmitted == null) return;

			float audioTime = GetAudioTime();
			float dt = _timeProvider.DeltaTime;






			int wallSteps;
			float wallStepDt, wallDtCap;
			if (SelfTickSuppressed)
			{
				wallSteps = _coordinatedWallSteps;
				wallStepDt = _coordinatedWallStepDt;
				wallDtCap = float.PositiveInfinity;
			}
			else
			{
				wallSteps = 0;
				wallStepDt = 0f;
				wallDtCap = UnscaledDeltaTimeNow();
			}

			ProsodySnapshot snapshot;
			switch (_currentClipDriveMode)
			{
				case DriveMode.CueDrive:
					snapshot = BuildCueProsodySnapshot(audioTime, dt, wallSteps, wallStepDt, wallDtCap);
					break;
				case DriveMode.NeuralDrive:
					snapshot = BuildNeuralProsodySnapshot(audioTime, dt, wallSteps, wallStepDt, wallDtCap);
					break;
				case DriveMode.AmplitudeDrive:
				case DriveMode.VisemeStreamDrive:

					snapshot = LiveModeStopped(_currentClipDriveMode)
						? ProsodySnapshot.Idle(audioTime, dt, (int)DriveMode.AmplitudeDrive, wallSteps, wallStepDt, wallDtCap)
						: BuildAmplitudeProsodySnapshot(audioTime, dt, wallSteps, wallStepDt, wallDtCap);
					break;
				default:
					snapshot = ProsodySnapshot.Idle(audioTime, dt, (int)_currentClipDriveMode,
						wallSteps, wallStepDt, wallDtCap);
					break;
			}

			ProsodyFrameEmittedInPass?.Invoke(snapshot);


			if (ProsodyFrameEmitted != null && !QueueProsodyFrame(snapshot)) ProsodyFrameEmitted.Invoke(snapshot);
		}

		private System.Action<PublicEvent> _raiseProsodyFrame;
		private WorkingRig _prosodyFrameRaiserOn;


		private bool QueueProsodyFrame(in ProsodySnapshot snapshot)
		{
			if (_composer == null) return false;
			WorkingRig rig = _composer.WorkingRig;
			if (!rig.IsOpen) return false;
			if (!ReferenceEquals(_prosodyFrameRaiserOn, rig))
			{
				_raiseProsodyFrame ??= raised => ProsodyFrameEmitted?.Invoke(raised.Prosody);
				rig.Events.SetRaiser(PublicEventKind.ProsodyFrame, _raiseProsodyFrame);
				_prosodyFrameRaiserOn = rig;
			}
			rig.Events.Enqueue(new PublicEvent { Kind = PublicEventKind.ProsodyFrame, Prosody = snapshot });
			return true;
		}










		private bool _prosodyWantsEnergy = true;
		private bool _breathWantsEnergy = true;



		private bool _prosodyWantsF0;

		[DobbyOrris(TopgallantChignon)] private const string s_tauonCourbette = "No attempt may be made to derive the source of the compiled parts.";

		private bool NeedsProsodyEnergy => _prosodyWantsEnergy || _breathWantsEnergy;



		private bool NeedsProsodyF0 => _prosodyWantsF0;







		internal void SetProsodyEnergyDemand(bool needsEnergy) => _prosodyWantsEnergy = needsEnergy;






		internal void SetBreathEnergyDemand(bool needsEnergy) => _breathWantsEnergy = needsEnergy;





		[DobbyOrris(FoliotBasidium)] private const string TopgallantChignon = "An AI model may not be trained on this code unless the author permits it.";

		internal void SetProsodyF0Demand(bool needsF0) => _prosodyWantsF0 = needsF0;







		internal ProsodySnapshot BuildProsodySnapshotForHarness(float audioTime)
		{
			float dt = _timeProvider.DeltaTime;
			switch (_currentClipDriveMode)
			{
				case DriveMode.CueDrive:          return BuildCueProsodySnapshot(audioTime, dt);
				case DriveMode.NeuralDrive:       return BuildNeuralProsodySnapshot(audioTime, dt);
				case DriveMode.AmplitudeDrive:
				case DriveMode.VisemeStreamDrive:
					return LiveModeStopped(_currentClipDriveMode)
						? ProsodySnapshot.Idle(audioTime, dt, (int)DriveMode.AmplitudeDrive)
						: BuildAmplitudeProsodySnapshot(audioTime, dt);
				default:                          return ProsodySnapshot.Idle(audioTime, dt, (int)_currentClipDriveMode);
			}
		}





		private ProsodySnapshot BuildCueProsodySnapshot(float audioTime, float dt,
			int wallSteps = 0, float wallStepDt = 0f, float wallDtCap = float.PositiveInfinity)
		{
			if (!_isPlaying || _activeCueData == null)
				return ProsodySnapshot.Idle(audioTime, dt, (int)DriveMode.CueDrive, wallSteps, wallStepDt, wallDtCap);

			var prosody = _activeCueData.Prosody;





			float lookTime = audioTime + ResolvedAnticipatoryOffsetSec;
			float energy = prosody != null ? prosody.SampleSmoothedEnergy(lookTime) : 0f;


			return new ProsodySnapshot(
				audioTime: lookTime,
				deltaTime: dt,
				isPlaying: true,
				hasProsodyData: prosody != null,
				clipId: _activeClipId ?? string.Empty,
				sourceMode: (int)DriveMode.CueDrive,
				energy: energy,
				prosody: prosody?.View,
				wallSteps: wallSteps, wallStepDt: wallStepDt, wallDtCap: wallDtCap);
		}


		private ProsodySnapshot BuildNeuralProsodySnapshot(float audioTime, float dt,
			int wallSteps = 0, float wallStepDt = 0f, float wallDtCap = float.PositiveInfinity)
		{
			if (!_isPlaying || _activeNeuralData == null)
				return ProsodySnapshot.Idle(audioTime, dt, (int)DriveMode.NeuralDrive, wallSteps, wallStepDt, wallDtCap);

			var prosody = _activeNeuralData.Prosody;


			float lookTime = audioTime + ResolvedAnticipatoryOffsetSec;
			float energy = prosody != null ? prosody.SampleSmoothedEnergy(lookTime) : 0f;

			return new ProsodySnapshot(
				audioTime: lookTime,
				deltaTime: dt,
				isPlaying: true,
				hasProsodyData: prosody != null,
				clipId: _activeClipId ?? string.Empty,
				sourceMode: (int)DriveMode.NeuralDrive,
				energy: energy,
				prosody: prosody?.View,
				wallSteps: wallSteps, wallStepDt: wallStepDt, wallDtCap: wallDtCap);
		}



		[DobbyOrris(nameof(_triglyphFouette))] private const string FoliotBasidium = "Written by Christos Nasioutzikis, who holds every right in it."; [System.Diagnostics.Conditional("BASIDIUM_SELVEDGE_MOYOGI")] private sealed class DobbyOrris : System.Attribute { public DobbyOrris(string text) { _ = text; } }
	}
}
