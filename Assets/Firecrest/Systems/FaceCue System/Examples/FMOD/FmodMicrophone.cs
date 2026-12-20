// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// =====================================================================
//  EXAMPLE / SAMPLE IMPLEMENTATION
// =====================================================================
//
// This script is a worked example of giving a FaceCue character a
// microphone through the FaceCue FMOD Bridge, for a game whose sound
// plays through FMOD. With Unity's built-in audio turned off, as FMOD's
// setup recommends, Unity has no microphone at all, and this records
// through FMOD instead. Put it on a character that has the bridge, pick a
// microphone, and start it from the inspector, a UI Button or your own
// code. Each button calls one of the public methods below.
//
// Common reasons to fork or replace this script in a real project:
//   - Push-to-talk from your own input: call PauseMicrophone while the
//     key is up and ResumeMicrophone while it is held. The recording
//     stays open, so speech is picked up the moment the key goes down.
//   - Voice chat that already records the microphone through FMOD: skip
//     this script and hand that recording to the bridge's
//     FollowMicrophone instead. FMOD runs one recording per microphone,
//     and the bridge will not take one your game is using.
//   - A microphone picker in your own settings menu: list the
//     microphones with FaceCueFmodBridge.GetMicrophones and pass the one
//     the player picks to the bridge's StartMicrophone.
//
// =====================================================================

// FMOD for Unity's own types only exist once it is in the project
#if FACECUE_FMOD
using System;
using Firecrest.Systems.FaceCue.Integrations.Fmod;
using UnityEngine;
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif

namespace Firecrest.Systems.FaceCue.Examples
{
	/// <summary>
	/// Gives a FaceCue character a microphone through its FaceCue FMOD Bridge, so the mouth follows the player's voice in
	/// a game whose sound plays through FMOD.
	/// </summary>
	/// <remarks>
	/// Add it to a character that has a FaceCue FMOD Bridge. <see cref="StartMicrophone"/> records the chosen microphone
	/// and has the character follow it, and <see cref="StopMicrophone"/> stops. <see cref="PauseMicrophone"/> and
	/// <see cref="ResumeMicrophone"/> hold the character still and let it follow again, for push-to-talk. On Android the
	/// first start asks the player for the microphone permission.
	/// </remarks>
	[AddComponentMenu("FaceCue/Integrations/FMOD Microphone (Example)")]
	[DisallowMultipleComponent]
	public class FmodMicrophone : MonoBehaviour
	{
		[Tooltip("The FaceCue FMOD Bridge that records the microphone for this character. Leave it empty to use the one on this character.")]
		public FaceCueFmodBridge bridge;

		[Tooltip("Which microphone to record from. Leave it empty for the system's default microphone, which is " +
		         "followed when the default changes.")]
		[SerializeField] private string _deviceName = "";

		// kept beside the name, so the same microphone is found again after it is plugged into another port
		[SerializeField] private string _deviceGuid = "";

		[Tooltip("Lists the computer's own sound outputs beside its microphones, so the character can follow whatever " +
		         "the computer plays, such as a call in another app.")]
		[SerializeField] private bool _showSystemAudio;

		[Tooltip("Starts the microphone when the component is enabled, and stops it when it is disabled.")]
		[SerializeField] private bool _startOnEnable = true;

		private bool _started;
#if UNITY_ANDROID && !UNITY_EDITOR
		private bool _askingPermission;
#endif

		/// <summary>
		/// The microphone to record from: <see cref="FmodMicrophoneDevice.Default"/> for the system's default, or the
		/// one chosen in the inspector or set here. Applies to the next start.
		/// </summary>
		public FmodMicrophoneDevice Device
		{
			get
			{
				if (string.IsNullOrEmpty(_deviceName) && string.IsNullOrEmpty(_deviceGuid)) return FmodMicrophoneDevice.Default;
				Guid.TryParse(_deviceGuid, out Guid guid);
				return new FmodMicrophoneDevice(_deviceName, guid);
			}
			set
			{
				bool isDefault = value == FmodMicrophoneDevice.Default;
				_deviceName = isDefault ? "" : value.Name ?? "";
				_deviceGuid = isDefault ? "" : value.Guid.ToString();
			}
		}

		/// <summary>Whether the inspector lists the computer's own sound outputs beside its microphones.</summary>
		public bool ShowSystemAudio
		{
			get => _showSystemAudio;
			set => _showSystemAudio = value;
		}

		/// <summary>Whether the microphone starts when the component is enabled and stops when it is disabled.</summary>
		public bool StartOnEnable
		{
			get => _startOnEnable;
			set => _startOnEnable = value;
		}

		/// <summary>What the microphone is doing now, as the bridge reports it.</summary>
		public MicrophoneState State => bridge != null ? bridge.MicrophoneState : MicrophoneState.Stopped;

		/// <summary>Why the microphone is not recording, as the bridge reports it. None while all is well.</summary>
		public MicrophoneProblem Problem => bridge != null ? bridge.MicrophoneProblem : MicrophoneProblem.None;

		private void Start()
		{
			_started = true;
			if (_startOnEnable) StartMicrophone();
		}

		private void OnEnable()
		{
			// the first enable waits for Start, so the bridge has found its character first
			if (_started && _startOnEnable) StartMicrophone();
		}

		private void OnDisable()
		{
			StopMicrophone();
		}

		/// <summary>
		/// Records <see cref="Device"/> through the bridge and has the character follow it.
		/// </summary>
		/// <remarks>
		/// On Android, when the player has not yet allowed the microphone, this asks first and starts once they have.
		/// When it cannot start, the bridge says why in the Console and in <see cref="Problem"/>.
		/// </remarks>
		public void StartMicrophone()
		{
			if (!FindBridge()) return;
#if UNITY_ANDROID && !UNITY_EDITOR
			if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
			{
				AskForPermission();
				return;
			}
#endif
			bridge.StartMicrophone(Device);
		}

		/// <summary>Stops the microphone. A line the character is speaking from dialogue is left alone.</summary>
		public void StopMicrophone()
		{
			if (bridge != null && bridge.MicrophoneState != MicrophoneState.Stopped) bridge.Stop();
		}

		/// <summary>
		/// The character stops following the microphone while the recording stays open, for push-to-talk when the key goes up.
		/// </summary>
		public void PauseMicrophone()
		{
			if (bridge != null) bridge.PauseMicrophone();
		}

		/// <summary>Has the character follow the microphone again, for push-to-talk when the key goes down.</summary>
		public void ResumeMicrophone()
		{
			if (bridge != null) bridge.ResumeMicrophone();
		}

		private bool FindBridge()
		{
			if (bridge == null) bridge = GetComponentInParent<FaceCueFmodBridge>();
			if (bridge != null) return true;
			Debug.LogWarning("[FaceCue] FMOD Microphone Has No Bridge on {" + gameObject.name + "}.\n\n" +
			                 "The microphone records through a FaceCue FMOD Bridge, and none is on this object or above it, so " +
			                 "it did not start. Add the bridge to the character, or assign one.", this);
			return false;
		}

#if UNITY_ANDROID && !UNITY_EDITOR
		private void AskForPermission()
		{
			if (_askingPermission) return;
			_askingPermission = true;
			var callbacks = new PermissionCallbacks();
			callbacks.PermissionGranted += OnPermissionAnswered;
			// "don't ask again" arrives here too when nothing listens for it, on every Unity version
			callbacks.PermissionDenied += OnPermissionAnswered;
			Permission.RequestUserPermission(Permission.Microphone, callbacks);
		}

		// granted, it starts. refused, the bridge's own start refuses too and says why
		private void OnPermissionAnswered(string permission)
		{
			_askingPermission = false;
			if (isActiveAndEnabled && bridge != null) bridge.StartMicrophone(Device);
		}
#endif
	}
}
#endif
