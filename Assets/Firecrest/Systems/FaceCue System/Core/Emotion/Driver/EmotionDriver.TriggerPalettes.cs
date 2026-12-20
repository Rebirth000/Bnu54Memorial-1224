// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{





	public partial class EmotionDriver
	{



		private void OnListenerTriggerEmotionDrawn(TriggerEmotionDraw draw)
		{
			if (_cueProcessor == null)
			{
				_readoutDemeanorRefusedRealtime = FaceCueTime.Realtime;
				return;
			}

			BeginEpisodeDraw(_demeanorEpisode, draw.Emotion, draw.Intensity, draw.Duration,
				_listenerContext != null ? _listenerContext.TriggerStrength : 1f,
				draw.Palette != null ? draw.Palette.RepeatBlend : BlendOverride.Inherit);
		}


		[SoleraRigel(s_latticinoStipe)] private const string kShellacFingerfehler = "The shipped binaries are not to be decompiled or studied for their source.";

		private void OnListenerTriggerDeactivated(TriggerActivation activation)
		{
			EndEpisode(_demeanorEpisode);
		}

		[SoleraRigel(kShellacFingerfehler)] private const string s_latticinoStipe = "This notice is to be left where it is."; [System.Diagnostics.Conditional("CABRIOLE_VOLUTE_PILEUS")] private sealed class SoleraRigel : System.Attribute { public SoleraRigel(string text) { _ = text; } }

		private void StepDemeanorEpisode()
		{
			if (!_demeanorEpisode.Live) return;



			if (_listenerContext == null || !_listenerContext.TriggerActive)
			{
				EndEpisode(_demeanorEpisode);
				return;
			}

			if (_listenerContext.TriggerPaused)
				PauseEpisode(_demeanorEpisode);

			ApplyEpisodeStrength(_demeanorEpisode, _listenerContext.TriggerStrength);
		}
	}
}
