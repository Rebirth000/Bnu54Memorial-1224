// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{



	public partial class SpeakerContext : ISetAsideTarget
	{
		private enum SetAsideMember
		{
			SetMicDevice,
			ClearMicDevice,
			TalkingDetection,
			TalkingAmplitudeThreshold,
			TalkingHoldSeconds,
			AudioTimeSource,
			SetAudioSource,
			BeginPhonemePlay,
			BeginAmplitudeSubscription,
			AddExternalDriveSource,
			UnregisterExternalDriveSource,
			SetVoiceSource,
		}

		private bool SetAsideSetMicDevice(string deviceName)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.SetMicDevice);
			call.O0 = deviceName;
			return true;
		}

		private bool SetAsideClearMicDevice()
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			brain.SetAside(this, (int)SetAsideMember.ClearMicDevice);
			return true;
		}

		private bool SetAsideTalkingDetection(TalkingDetectionMode value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.TalkingDetection);
			call.I0 = (int)value;
			return true;
		}

		private bool SetAsideTalkingAmplitudeThreshold(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.TalkingAmplitudeThreshold);
			call.F0 = value;
			return true;
		}

		private bool SetAsideTalkingHoldSeconds(float value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.TalkingHoldSeconds);
			call.F0 = value;
			return true;
		}

		private bool SetAsideAudioTimeSource(IAudioTimeSource value)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.AudioTimeSource);
			call.O0 = value;
			return true;
		}

		private bool SetAsideSetAudioSource(AudioSource source)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.SetAudioSource);
			call.O0 = source;
			return true;
		}

		private bool SetAsideBeginPhonemePlay(PhonemeDriveSource source, InterruptedLineMode? interruption)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BeginPhonemePlay);
			call.O0 = source;
			call.B0 = interruption.HasValue; call.I0 = (int)interruption.GetValueOrDefault();
			return true;
		}

		private bool SetAsideBeginAmplitudeSubscription(AmplitudeSubscription sub)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.BeginAmplitudeSubscription);
			call.O0 = sub;
			return true;
		}

		private bool SetAsideAddExternalDriveSource(PhonemeDriveSource source)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.AddExternalDriveSource);
			call.O0 = source;
			return true;
		}

		private bool SetAsideUnregisterExternalDriveSource(PhonemeDriveSource source)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.UnregisterExternalDriveSource);
			call.O0 = source;
			return true;
		}

		private bool SetAsideSetVoiceSource(IVoiceSource source)
		{
			FaceCueBrain brain = SetAsideBrain();
			if (brain == null) return false;
			ref SetAsideCall call = ref brain.SetAside(this, (int)SetAsideMember.SetVoiceSource);
			call.O0 = source;
			return true;
		}

		void ISetAsideTarget.ReplaySetAside(in SetAsideCall call)
		{
			switch ((SetAsideMember)call.Member)
			{
				case SetAsideMember.SetMicDevice: SetMicDevice((string)call.O0); break;
				case SetAsideMember.ClearMicDevice: ClearMicDevice(); break;
				case SetAsideMember.TalkingDetection: TalkingDetection = (TalkingDetectionMode)call.I0; break;
				case SetAsideMember.TalkingAmplitudeThreshold: TalkingAmplitudeThreshold = call.F0; break;
				case SetAsideMember.TalkingHoldSeconds: TalkingHoldSeconds = call.F0; break;
				case SetAsideMember.AudioTimeSource: AudioTimeSource = (IAudioTimeSource)call.O0; break;
				case SetAsideMember.SetAudioSource: SetAudioSource((AudioSource)call.O0); break;
				case SetAsideMember.BeginPhonemePlay: BeginPhonemePlay((PhonemeDriveSource)call.O0, call.B0 ? (InterruptedLineMode)call.I0 : (InterruptedLineMode?)null); break;
				case SetAsideMember.BeginAmplitudeSubscription: BeginAmplitudeSubscription((AmplitudeSubscription)call.O0); break;
				case SetAsideMember.AddExternalDriveSource: AddExternalDriveSource((PhonemeDriveSource)call.O0); break;
				case SetAsideMember.UnregisterExternalDriveSource: UnregisterExternalDriveSource((PhonemeDriveSource)call.O0); break;
				case SetAsideMember.SetVoiceSource: SetVoiceSource((IVoiceSource)call.O0); break;
			}
		}
	}
}
