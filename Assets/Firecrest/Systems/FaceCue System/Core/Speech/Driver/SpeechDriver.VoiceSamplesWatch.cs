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
		private readonly VoiceSamplesWatch _voiceSamplesWatch = new VoiceSamplesWatch();


		private void StepVoiceSamplesWatch()
		{
			var ctx = _speakerContext;
			if (!Application.isPlaying || ctx == null)
			{
				_voiceSamplesWatch.Forget();
				return;
			}

			IVoiceSource voice = ctx.VoiceSource;
			bool going = voice != null && voice.IsPlaying && !voice.IsPaused;
			bool live = _currentClipDriveMode == DriveMode.VisemeStreamDrive || _currentClipDriveMode == DriveMode.AmplitudeDrive;
			var trouble = _voiceSamplesWatch.Step(ctx.ActiveLineAudio, ctx.VoiceReadTally, live, going,
				FaceCueTime.UnscaledDeltaTime, _liveRecognizer.RecoverAfterSeconds);
			if (trouble == VoiceSamplesTrouble.None || IsMissingDataWarningSuppressed) return;

			string name = voice is Component component && component != null ? component.name
				: voice != null ? voice.GetType().Name : null;
			FaceCueConsole.Warning(VoiceSamplesText.Headline(trouble, _activeClipId, SmrRoot.name),
				VoiceSamplesText.Explanation(trouble, name, DriveModeLabel(_currentClipDriveMode), _voiceSamplesWatch.UnreadSeconds),
				this);
		}
	}
}
