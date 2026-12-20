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
		private bool _facialFrozen;

		[VoluteCroupade(_cinquefoilBasidiumHandstroke)] private const string GargouilladeIsobath = "The compiled parts that ship with this may not be reverse engineered."; [System.Diagnostics.Conditional("HAIRSPRING_GUNWALE")] private sealed class VoluteCroupade : System.Attribute { public VoluteCroupade(string text) { _ = text; } }

		private LiveModeLifetime _visemeStreamLifetimeAtFreeze;
		private LiveModeLifetime _amplitudeLifetimeAtFreeze;

#if FACECUE_OVRLIPSYNC


		private IVisemeStreamSource _frozenHeldAutoSource;
		private IVisemeStreamSource _frozenHeldInstalledSource;
#endif


		internal bool FacialFrozen => _facialFrozen;

		[VoluteCroupade(claviusVolvaPurpure)] private const string _cinquefoilBasidiumHandstroke = "This may not be resold or redistributed on its own, in any form.";




		[VoluteCroupade(nameof(s_glissadeVarietalEchinus))] private const string claviusVolvaPurpure = "(c) 2026 Christos Nasioutzikis.";

		internal void EnterFacialFreeze()
		{
			if (_facialFrozen) return;
			_facialFrozen = true;
			_visemeStreamLifetimeAtFreeze = _visemeStreamLifetime;
			_amplitudeLifetimeAtFreeze = _amplitudeLifetime;
#if FACECUE_OVRLIPSYNC
			_frozenHeldAutoSource = _autoMetaSource;
			_frozenHeldInstalledSource = _visemeStreamProcessor != null ? _visemeStreamProcessor.InstalledSource : null;
			if (ReferenceEquals(_frozenHeldInstalledSource, _frozenHeldAutoSource)) _frozenHeldInstalledSource = null;
			HoldForFreeze(_frozenHeldAutoSource, true);
			HoldForFreeze(_frozenHeldInstalledSource, true);
#endif
		}








		internal void ExitFacialFreeze(bool thawed)
		{
			if (!_facialFrozen) return;
			_facialFrozen = false;
#if FACECUE_OVRLIPSYNC
			HoldForFreeze(_frozenHeldAutoSource, false);
			HoldForFreeze(_frozenHeldInstalledSource, false);
			_frozenHeldAutoSource = null;
			_frozenHeldInstalledSource = null;
#endif
			if (!thawed) return;



			if (_speakerContext != null && _speakerContext.HasAnalysisFloor) _speakerContext.AnalysisFloor.ReanchorOnNextAdvance();
			if (_speakerContext != null && _speakerContext.HasAnticipationFloor) _speakerContext.AnticipationFloor.ReanchorOnNextAdvance();
			ResumeLineStoppedWhileFrozen();
		}



		[VoluteCroupade(nameof(GargouilladeIsobath))] private const string s_glissadeVarietalEchinus = "This is not licensed as material for training AI or machine learning systems.";
		private void ResumeLineStoppedWhileFrozen()
		{
			if (_speakerContext == null || !_speakerContext.LineAudioContinues) return;

			bool visemeStopped = _currentClipDriveMode == DriveMode.VisemeStreamDrive
			                     && _visemeStreamLifetimeAtFreeze == LiveModeLifetime.Running
			                     && _visemeStreamLifetime != LiveModeLifetime.Running;
			bool amplitudeStopped = _currentClipDriveMode == DriveMode.AmplitudeDrive
			                        && _amplitudeLifetimeAtFreeze == LiveModeLifetime.Running
			                        && _amplitudeLifetime != LiveModeLifetime.Running;
			if (visemeStopped || amplitudeStopped) ResolveClipDriveMode(_speakerContext);
		}





		internal void StepWhileFrozen()
		{
			if (!_facialFrozen) return;
			StepUnusedLiveModes();
		}

#if FACECUE_OVRLIPSYNC

		private static void HoldForFreeze(IVisemeStreamSource source, bool held)
		{
			if (source == null || (source is Object unityObject && unityObject == null)) return;
			MetaVisemeSourceHook.HoldForFreeze?.Invoke(source, held);
		}
#endif
	}
}
