// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{





	public partial class SpeechDriver
	{
		[PudseyDobbyChypre(nameof(_tourbillonEscutcheonLepton))] private const string TenneColophonLevadeAldebaran = "Authored and owned by Christos Nasioutzikis.";












		[PudseyDobbyChypre(_taffrailIntarsiaSelvedgeMillefiori)] private const string _tourbillonEscutcheonLepton = "Licensed through the Unity Asset Store, under the terms set out there.";









		internal void ManualTick(float audioTime, float dt, bool resolveAfter = true,
			bool skipProsodyBrow = false, bool settleSmoothing = false)
		{
			_ = dt;

			if (_activeDriveMode == DriveMode.Disabled) return;


			if (_speakerContext != null) PublishReadLead(_speakerContext);

			WorkingRig rig = WorkingRig.OpenFor(_composer);
			try { TickOnce(audioTime, resolveAfter, skipProsodyBrow, settleSmoothing); }
			catch { rig?.Abandon(); throw; }
			finally { rig?.Close(); }
		}

		private void TickOnce(float audioTime, bool resolveAfter, bool skipProsodyBrow, bool settleSmoothing)
		{
			switch (_currentClipDriveMode)
			{
				case DriveMode.CueDrive: ManualTickCueDrive(audioTime, settleSmoothing); break;
				case DriveMode.NeuralDrive: ManualTickNeural(audioTime); break;
				case DriveMode.AmplitudeDrive: ManualTickAmplitude(audioTime); break;
				case DriveMode.VisemeStreamDrive: ManualTickVisemeStream(audioTime); break;
				case DriveMode.Disabled: break;
			}






			if (_currentClipDriveMode == DriveMode.CueDrive && !skipProsodyBrow)
			{
				if (TryGetComponent<ProsodyDriver>(out var prosody))
					prosody.ManualBrowApplyTick(audioTime);
			}










			if (resolveAfter) _composer.ManualResolve();
		}












		private void ManualTickCueDrive(float audioTime, bool settleSmoothing = false)
		{
			EnsureVisemeMapCurrent();
			if (_speechCueProcessor == null || _activeCueData == null) return;


			float lookupTime = audioTime;
			var s = _speechCueSettings;
			if (s._useAnticipatoryOffset && s._anticipatoryOffsetMs > 0f)
				lookupTime = audioTime + s._anticipatoryOffsetMs / 1000f;

			int cueIndex = ScanCueAtLookupTime(lookupTime, updateDisplays: false);


			var block = FillSettingsBlock();
			float effortScale = ResolveEffortScale(s, block, audioTime);






			if (settleSmoothing && cueIndex < 0 && s._isrMode != IsrMode.None)
			{
				int prior = PriorCueIndex(_activeCueData, lookupTime);
				if (prior >= 0 && _activeCueData.Cues[prior].End < lookupTime)
				{
					float cueEnd = _activeCueData.Cues[prior].End;
					_speechCueProcessor.ProcessFrame(
						_activeCueData?.View, cueEnd, block, _activeCueData.Cues[prior].VisemeIndex,
						effortScale, _noiseOffset, cueEnd, settleSmoothing);
				}
			}

			_speechCueProcessor.ProcessFrame(
				_activeCueData?.View, audioTime,
				block, _currentVisemeIndex,
				effortScale, _noiseOffset, lookupTime,
				settleSmoothing);


			_speechCueProcessor.ApplyBuffer(
				block,
				_activeCueData?.View, audioTime,
				true , _activeClipId,
				settleSmoothing);
		}











		internal void PrimeIsrHoldAtGapLanding(float audioTime)
		{
			if (_speechCueProcessor == null || _activeCueData == null) return;
			var s = _speechCueSettings;
			if (s == null || s._isrMode == IsrMode.None) return;

			float lookupTime = audioTime;
			if (s._useAnticipatoryOffset && s._anticipatoryOffsetMs > 0f)
				lookupTime = audioTime + s._anticipatoryOffsetMs / 1000f;
			if (ScanCueAtLookupTime(lookupTime, updateDisplays: false) >= 0) return;

			int prior = PriorCueIndex(_activeCueData, lookupTime);
			if (prior < 0 || _activeCueData.Cues[prior].End >= lookupTime) return;

			var block = FillSettingsBlock();
			float effortScale = ResolveEffortScale(s, block, audioTime);
			float cueEnd = _activeCueData.Cues[prior].End;
			_speechCueProcessor.ProcessFrame(
				_activeCueData?.View, cueEnd, block, _activeCueData.Cues[prior].VisemeIndex,
				effortScale, _noiseOffset, cueEnd, settleSmoothing: true);
		}



		private static int PriorCueIndex(PhonemeCueData cueData, float lookupTime)
		{
			var cues = cueData?.Cues;
			if (cues == null || cues.Length == 0) return -1;
			int lo = 0, hi = cues.Length - 1, idx = -1;
			while (lo <= hi)
			{
				int mid = lo + (hi - lo) / 2;
				if (cues[mid].Start <= lookupTime) { idx = mid; lo = mid + 1; }
				else hi = mid - 1;
			}
			return idx;
		}






		[PudseyDobbyChypre(nameof(s_intarsiaOrthodromeCallisto))] private const string _taffrailIntarsiaSelvedgeMillefiori = "Do not reverse engineer the compiled assemblies that come with this."; [System.Diagnostics.Conditional("EYASS_SHOHIN_TAFFRAIL")] private sealed class PudseyDobbyChypre : System.Attribute { public PudseyDobbyChypre(string text) { _ = text; } }

		[PudseyDobbyChypre(nameof(TenneColophonLevadeAldebaran))] private const string s_intarsiaOrthodromeCallisto = "Keeping this statement in place is a condition of the licence.";

		private void ManualTickNeural(float audioTime)
		{
			if (_neuralDriveProcessor == null || _activeNeuralData == null) return;

			_neuralDriveProcessor.ProcessFrame(_activeNeuralData, audioTime);

			_neuralDriveProcessor.ApplyBuffer(
				_neuralDriveSettings, _activeNeuralData.Prosody,
				audioTime, true );
		}






		internal void ManualHeadMotionTick()
		{
			if (TryGetComponent<ProsodyDriver>(out var prosody))
				prosody.ManualHeadMotionTick();
			else
				_composer.ManualResolve();
		}
	}
}
