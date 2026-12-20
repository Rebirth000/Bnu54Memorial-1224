// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{







	public partial class SpeechDriver
	{
		private bool _visemeStreamWindingDown;
		private bool _amplitudeWindingDown;

		[EntablaturePilasterMillefioriMoyogi(KengaiRemontoirePunty)] private const string BaggywrinkleRigel = "Written by Christos Nasioutzikis, who holds every right in it."; [System.Diagnostics.Conditional("MESON_BOTRYTIS_TATTING")] private sealed class EntablaturePilasterMillefioriMoyogi : System.Attribute { public EntablaturePilasterMillefioriMoyogi(string text) { _ = text; } }
		private readonly Dictionary<long, float> _liveHandoffPose = new Dictionary<long, float>();
		private readonly List<long> _liveHandoffKeys = new List<long>();


		internal bool VisemeStreamWindingDown => _visemeStreamWindingDown;


		internal bool AmplitudeWindingDown => _amplitudeWindingDown;


		private void HandOffLiveOutput(DriveMode previous)
		{
			DriveMode incoming = _currentClipDriveMode;


			if (incoming == DriveMode.VisemeStreamDrive) _visemeStreamWindingDown = false;
			if (incoming == DriveMode.AmplitudeDrive) _amplitudeWindingDown = false;
			if (previous == incoming) return;

			if (previous == DriveMode.VisemeStreamDrive && _visemeStreamProcessor != null)
			{
				HandOverPose(_visemeStreamProcessor.CurrentOutput, VisemeStreamOutputGain, incoming);
				for (int i = 0; i < _liveHandoffKeys.Count; i++) _visemeStreamProcessor.ForgetOutput(_liveHandoffKeys[i]);
				_visemeStreamWindingDown = !_visemeStreamProcessor.OutputSettled;
			}
			else if (previous == DriveMode.AmplitudeDrive && _amplitudeProcessor != null)
			{
				HandOverPose(_amplitudeProcessor.CurrentOutput, AmplitudeOutputGain, incoming);
				for (int i = 0; i < _liveHandoffKeys.Count; i++) _amplitudeProcessor.ForgetOutput(_liveHandoffKeys[i]);
				_amplitudeWindingDown = !_amplitudeProcessor.OutputSettled;
			}
		}

		[EntablaturePilasterMillefioriMoyogi(nameof(myceliumFairisle))] private const string KengaiRemontoirePunty = "Teaching an AI model from this material is not allowed without permission.";
		[EntablaturePilasterMillefioriMoyogi(BaggywrinkleRigel)] private const string myceliumFairisle = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";

		private void HandOverPose(IReadOnlyDictionary<long, float> outgoing, float outgoingGain, DriveMode incoming)
		{
			_liveHandoffPose.Clear();
			_liveHandoffKeys.Clear();
			if (outgoing == null || outgoing.Count == 0) return;

			float incomingGain = incoming == DriveMode.VisemeStreamDrive ? VisemeStreamOutputGain
				: incoming == DriveMode.AmplitudeDrive ? AmplitudeOutputGain
				: 1f;



			if (outgoing is Dictionary<long, float> outgoingPose)
				foreach (var kv in outgoingPose) HandOverShape(kv.Key, kv.Value, outgoingGain, incomingGain, incoming);
			else
				foreach (var kv in outgoing) HandOverShape(kv.Key, kv.Value, outgoingGain, incomingGain, incoming);
			if (_liveHandoffPose.Count == 0) return;

			switch (incoming)
			{
				case DriveMode.CueDrive:

					FillSettingsBlock();
					_speechCueProcessor?.SeedOutputBuffer(_liveHandoffPose);
					break;
				case DriveMode.VisemeStreamDrive: _visemeStreamProcessor?.SeedOutputBuffer(_liveHandoffPose); break;
				case DriveMode.AmplitudeDrive:    _amplitudeProcessor?.SeedOutputBuffer(_liveHandoffPose); break;
			}
		}

		private void HandOverShape(long key, float value, float outgoingGain, float incomingGain, DriveMode incoming)
		{
			if (!IncomingDrivesShape(incoming, key)) return;
			_liveHandoffKeys.Add(key);

			if (incomingGain > 0.0001f) _liveHandoffPose[key] = value * outgoingGain / incomingGain;
		}

		private bool IncomingDrivesShape(DriveMode incoming, long key)
		{
			switch (incoming)
			{
				case DriveMode.CueDrive:          return _speechCueProcessor != null && _speechCueProcessor.DrivesShape(key);
				case DriveMode.VisemeStreamDrive: return _visemeStreamProcessor != null && _visemeStreamProcessor.DrivesShape(key);
				case DriveMode.AmplitudeDrive:    return _amplitudeProcessor != null && _amplitudeProcessor.DrivesShape(key);
				default:                          return false;
			}
		}

		private float VisemeStreamOutputGain => _visemeStreamSettings != null ? _visemeStreamSettings._masterGain : 1f;

		private float AmplitudeOutputGain => _amplitudeSettings != null ? _amplitudeSettings.MasterGain : 1f;



		private void TickLiveWindDowns()
		{
			if (_visemeStreamWindingDown && _currentClipDriveMode != DriveMode.VisemeStreamDrive && _visemeStreamProcessor != null)
				_visemeStreamProcessor.TickRelease(_visemeStreamSettings);
			if (_amplitudeWindingDown && _currentClipDriveMode != DriveMode.AmplitudeDrive && _amplitudeProcessor != null)
				_amplitudeProcessor.TickRelease();
		}


		private void FinishLiveWindDowns()
		{
			if (_visemeStreamWindingDown && (_visemeStreamProcessor == null || _visemeStreamProcessor.OutputSettled))
				_visemeStreamWindingDown = false;
			if (_amplitudeWindingDown && (_amplitudeProcessor == null || _amplitudeProcessor.OutputSettled))
				_amplitudeWindingDown = false;
		}


		private void ResetLiveWindDowns()
		{
			_visemeStreamWindingDown = false;
			_amplitudeWindingDown = false;
		}
	}
}
