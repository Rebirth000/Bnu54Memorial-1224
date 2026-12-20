// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// =====================================================================
//  EXAMPLE / SAMPLE IMPLEMENTATION
// =====================================================================
//
// This script is a worked example of how to feed a live microphone into
// SpeakerContext. It wraps Unity's Microphone API, picks devices via the
// inspector dropdown, and sets SpeakerContext's mic-device annotation so
// the read path tracks the mic write head instead of the AudioSource
// playback position.
//
// Common reasons to fork or replace this script in a real project:
//   - Push-to-talk wiring driven from your game input layer instead of
//     manual Start / Stop buttons.
//   - Voice activity detection that gates StartRecording / StopRecording.
//   - A different start time (always-on while enabled, demand-driven
//     refcounting, scene-specific automation).
//
// Setting the SpeakerContext annotation is the only handshake FaceCue
// requires. External mic code that prefers to manage Microphone.Start
// itself can do that and just call SetMicDevice / ClearMicDevice when
// the mic toggles.
//
// =====================================================================

// Unity has no Microphone API in a WebGL player. The component still compiles there, so a scene saved
// with it loads the same on every platform, and only the microphone calls themselves are left out. In
// the editor the microphone works whatever the build target is.
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.LiveMic
{
	/// <summary>
	/// Reference wrapper for Unity's <see cref="Microphone"/> API. Captures
	/// live audio into an <see cref="AudioSource"/> the host has assigned,
	/// then sets <see cref="SpeakerContext"/>'s mic annotation so amplitude
	/// reads use the mic-position fork. Designed as a polished demo, not
	/// required for FaceCue to consume mic audio.
	/// </summary>
	/// <remarks>
	/// The MB does not own its own <see cref="AudioSource"/>. It writes to
	/// whichever AudioSource the host has assigned, which may be the same
	/// one <see cref="SpeakerContext"/> already watches (shape A, mic-start
	/// replaces the prior clip), or a separate one the host then re-points
	/// SpeakerContext at via <see cref="SpeakerContext.SetAudioSource"/>
	/// (shape B). Both shapes work without any code change here.
	/// </remarks>
	[DisallowMultipleComponent]
	public class LiveSpeakerMicrophone : MonoBehaviour
	{
		[Tooltip("The audio source the captured microphone sound plays through. " +
		         "Usually the same one the character is already listening to, but it " +
		         "can be a separate source you point the character at instead.")]
		[SerializeField] private AudioSource _audioSource;

		[Tooltip("The FaceCue voice source this microphone feeds. It is told to follow " +
		         "the live microphone while recording, and to stop following when " +
		         "recording ends. Required.")]
		[SerializeField] private SpeakerContext _speakerContext;

		[Tooltip("Which microphone to record from. Leave empty to use the system " +
		         "default device.")]
		[SerializeField] private string _deviceName = "";

		// read only where a microphone exists, so a WebGL player compiles these three unused
#pragma warning disable CS0414
		[Tooltip("Recording quality, in samples per second. Higher captures more detail. " +
		         "Pulled back automatically if the chosen microphone cannot reach it.")]
		[SerializeField] private int _frequency = 44100;

		[Tooltip("How much of the most recent audio to keep on hand, in seconds. A " +
		         "longer window rides out brief hitches at the cost of more memory.")]
		[SerializeField, Range(0.1f, 10f)] private float _bufferSeconds = 1f;

		[Tooltip("Silence playback while recording so the player doesn't hear their own " +
		         "voice echoed back. Usually what you want.")]
		[SerializeField] private bool _muteOnStart = true;
#pragma warning restore CS0414

		// runtime
		private bool _isRecording;
		private string _activeDevice;

		// the AudioSource settings the recording borrows, kept so stopping hands the source back the way
		// it was found rather than the way the microphone needed it
		private bool _priorLoop;
		private bool _priorMute;
		private bool _hasPriorState;

		/// <summary>Configured microphone device name. Empty = system default.</summary>
		public string DeviceName { get => _deviceName; set => _deviceName = value; }

		/// <summary>Assigned audio source (may be null if not yet wired).</summary>
		public AudioSource AudioSource => _audioSource;

		/// <summary>Assigned speaker context (may be null if not yet wired).</summary>
		public SpeakerContext SpeakerContext => _speakerContext;

		/// <summary>True between StartRecording and StopRecording.</summary>
		public bool IsRecording => _isRecording;

		/// <summary>Device name captured at StartRecording. Empty when default.</summary>
		public string ActiveDevice => _activeDevice;


		/// <summary>
		/// Starts mic capture, assigns the resulting clip to the wired AudioSource,
		/// plays it, and sets the SpeakerContext mic annotation. No-op if already
		/// recording. Logs an error and returns if references are missing or the
		/// device is unavailable.
		/// </summary>
		public void StartRecording()
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			Debug.LogWarning("[FaceCue] Microphone Not Available on {" + gameObject.name + "}.\n\n" +
			                 "A browser build has no microphone of its own, so recording did not start. For live " +
			                 "voice in a browser, bring a microphone solution that plays into the character's Audio " +
			                 "Source.", this);
#else
			// with Disable Unity Audio on, Unity lists no microphones at all. its configuration reads a rate of 0 then,
			// and reading it logs nothing, unlike the output rate
			if (AudioSettings.GetConfiguration().sampleRate <= 0)
			{
				Debug.LogWarning("[FaceCue] Microphone Not Available on {" + gameObject.name + "}.\n\n" +
				                 "Disable Unity Audio is on in Project Settings > Audio, so Unity has no microphone to " +
				                 "record from, and recording did not start. With FMOD in the project, use FMOD Microphone, " +
				                 "which records through FMOD. Without it, turn Disable Unity Audio off.", this);
				return;
			}
			if (_isRecording)
			{
				Debug.LogWarning("[FaceCue] Microphone Already Recording on {" +
				                 (_activeDevice.Length > 0 ? _activeDevice : "Default Device") + "}.\n\n" +
				                 "A second recording did not start. Call StopRecording before changing the device.", this);
				return;
			}
			if (_audioSource == null)
			{
				Debug.LogError("[FaceCue] Microphone Not Started on {" + gameObject.name + "}.\n\n" +
				               "The microphone plays through the Audio Source field, and it is empty, so recording did " +
				               "not start. Assign the character's Audio Source in the inspector.", this);
				return;
			}
			if (_speakerContext == null)
			{
				Debug.LogError("[FaceCue] Microphone Not Started on {" + gameObject.name + "}.\n\n" +
				               "The microphone tells the character's Speaker Context that it is live, and the Speaker " +
				               "Context field is empty, so recording did not start. Assign it in the inspector.", this);
				return;
			}

			// empty string maps to Unity's null (default device)
			string device = string.IsNullOrEmpty(_deviceName) ? null : _deviceName;

			if (device != null)
			{
				bool found = false;
				var devs = Microphone.devices;
				for (int i = 0; i < devs.Length; i++)
				{
					if (devs[i] == device) { found = true; break; }
				}
				if (!found)
				{
					Debug.LogError("[FaceCue] Microphone {" + device + "} Not Found.\n\n" +
					               "No microphone by that name is connected, so recording did not start. The connected " +
					               "microphones are {" + string.Join(", ", devs) + "}. Pick one of them, or leave the " +
					               "device name empty for the default.", this);
					return;
				}
			}

			// clamp to device caps. caps return (0, 0) when device claims unbounded.
			Microphone.GetDeviceCaps(device, out int minF, out int maxF);
			int freq = (minF == 0 && maxF == 0) ? _frequency : Mathf.Clamp(_frequency, minF, maxF);

			AudioClip micClip = Microphone.Start(device, true,
				Mathf.Max(1, Mathf.CeilToInt(_bufferSeconds)), freq);
			if (micClip == null)
			{
				Debug.LogError("[FaceCue] Microphone {" + (device ?? "Default Device") + "} Did Not Start.\n\n" +
				               "Unity could not open the microphone, usually because the app has no permission to " +
				               "use it or another program holds it, so recording did not start. Check the system's " +
				               "microphone permission.", this);
				return;
			}

			_activeDevice = device ?? "";

			// captured here, past every refusal above, so a start that never happened cannot leave state to
			// restore. A microphone clip is endless and so has to loop, but that is the recording's need,
			// not the source's setting: left behind it makes the next ordinary clip played through this
			// source repeat forever.
			_priorLoop = _audioSource.loop;
			_priorMute = _audioSource.mute;
			_hasPriorState = true;

			_audioSource.clip = micClip;
			_audioSource.loop = true;
			_audioSource.mute = _muteOnStart;
			_audioSource.Play();

			// SetMicDevice accepts empty string as "system default". IsMicBacked
			// still engages so the read-fork runs for default-device recording too.
			_speakerContext.SetMicDevice(_activeDevice);

			_isRecording = true;
#endif
		}

		/// <summary>
		/// Stops mic capture, stops the AudioSource, clears the SpeakerContext mic
		/// annotation. No-op if not recording.
		/// </summary>
		public void StopRecording()
		{
			if (!_isRecording) return;

#if !UNITY_WEBGL || UNITY_EDITOR
			string device = string.IsNullOrEmpty(_activeDevice) ? null : _activeDevice;
			if (Microphone.IsRecording(device)) Microphone.End(device);
#endif

			if (_audioSource != null)
			{
				_audioSource.Stop();
				_audioSource.clip = null;

				// every property the start wrote is put back, not just the clip. Restored rather than
				// forced to a fixed value, so a source that was authored looping stays that way.
				if (_hasPriorState)
				{
					_audioSource.loop = _priorLoop;
					_audioSource.mute = _priorMute;
				}
			}

			_hasPriorState = false;

			_speakerContext?.ClearMicDevice();

			_isRecording = false;
			_activeDevice = null;
		}

		private void OnValidate()
		{
			if (_audioSource == null) _audioSource = GetComponent<AudioSource>();
			if (_speakerContext == null) _speakerContext = GetComponent<SpeakerContext>();
		}

		private void OnDisable()
		{
			// defensive cleanup so disabling the MB or scene teardown doesn't leak
			// a Microphone.Start handle across domain reloads
			if (_isRecording) StopRecording();
		}
	}
}
