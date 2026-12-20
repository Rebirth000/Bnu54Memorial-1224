// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// Themed CustomEditor for LiveSpeakerMicrophone. Provides a device-name
// dropdown populated from Microphone.devices, an audio-settings block,
// and the manual Start / Stop controls. Internal Status shows current
// recording state + active device.

#if UNITY_EDITOR
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.LiveMic.Editor
{
	/// <summary>
	/// CustomEditor for <see cref="LiveSpeakerMicrophone"/>. Renders the wired
	/// AudioSource + SpeakerContext references, a device dropdown populated
	/// from <see cref="Microphone.devices"/>, audio-format settings, and
	/// manual Start / Stop buttons. Refreshes the device list every two
	/// seconds so plug / unplug shows up without a manual refresh.
	/// </summary>
	[CustomEditor(typeof(LiveSpeakerMicrophone))]
	[CanEditMultipleObjects]
	public class LiveSpeakerMicrophoneEditor : UnityEditor.Editor
	{
		const string FoldKeyPrefix = "FaceCueEditor.LiveSpeakerMicrophone.";

		SerializedProperty _audioSource;
		SerializedProperty _speakerContext;
		SerializedProperty _deviceName;
		SerializedProperty _frequency;
		SerializedProperty _bufferSeconds;
		SerializedProperty _muteOnStart;

		string[] _deviceCache = System.Array.Empty<string>();
		double _lastDeviceRefresh;

		void OnEnable()
		{
			_audioSource    = serializedObject.FindProperty("_audioSource");
			_speakerContext = serializedObject.FindProperty("_speakerContext");
			_deviceName     = serializedObject.FindProperty("_deviceName");
			_frequency      = serializedObject.FindProperty("_frequency");
			_bufferSeconds  = serializedObject.FindProperty("_bufferSeconds");
			_muteOnStart    = serializedObject.FindProperty("_muteOnStart");
			RefreshDevices();
		}

		void RefreshDevices()
		{
			_deviceCache = Microphone.devices;
			_lastDeviceRefresh = EditorApplication.timeSinceStartup;
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();
			FaceCueInspector.BeginThemedInspector(target, cull: false);
			try
			{
				FaceCueInspector.WindowHeader("Live Speaker Microphone",
					"Records from a microphone and feeds it to a FaceCue voice source as live input");

				FaceCueInspector.BodyOrPlaceholder(() =>
				{
					DrawReferences();
					DrawDevice();
					DrawAudioSettings();
					DrawControls();
					DrawInternalStatus();
				});
			}
			finally { FaceCueInspector.EndThemedInspector(); }
			serializedObject.ApplyModifiedProperties();
		}

		void DrawReferences()
		{
			FaceCueInspector.Title("References", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.Field(_audioSource, "Audio Source", FaceCueInspectorTier.Basic);
					FaceCueInspector.Field(_speakerContext, "Speaker Context", FaceCueInspectorTier.Basic);
				}, gateOn: FaceCueInspectorTier.Basic), gateOn: FaceCueInspectorTier.Basic);
		}

		void DrawDevice()
		{
			FaceCueInspector.Title("Device", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					// poll every two seconds so plug/unplug surfaces without an explicit refresh
					if (EditorApplication.timeSinceStartup - _lastDeviceRefresh > 2.0)
						RefreshDevices();

					// index 0 is the system default, stored as an empty device name
					var options = new string[_deviceCache.Length + 1];
					options[0] = "(System Default)";
					for (int i = 0; i < _deviceCache.Length; i++) options[i + 1] = _deviceCache[i];

					int currentIdx = 0;
					string current = _deviceName.stringValue;
					for (int i = 0; i < _deviceCache.Length; i++)
					{
						if (_deviceCache[i] == current) { currentIdx = i + 1; break; }
					}

					FaceCueInspector.IntDropdownField("Device", options,
						() => currentIdx,
						newIdx =>
						{
							if (newIdx == currentIdx) return;
							// applied here, the themed list can call back after this draw's Apply
							_deviceName.serializedObject.Update();
							_deviceName.stringValue = newIdx == 0 ? "" : _deviceCache[newIdx - 1];
							_deviceName.serializedObject.ApplyModifiedProperties();
						},
						FaceCueInspectorTier.Basic, tooltip: _deviceName.tooltip);

					// raw string field for runtime overrides
					FaceCueInspector.Field(_deviceName, "Device Name (Override)", FaceCueInspectorTier.Expert);
				}, gateOn: FaceCueInspectorTier.Basic), gateOn: FaceCueInspectorTier.Basic);
		}

		void DrawAudioSettings()
		{
			FaceCueInspector.Title("Audio Settings", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.Field(_frequency, "Frequency (Hz)", FaceCueInspectorTier.Expert);
					FaceCueInspector.Field(_bufferSeconds, "Buffer Length (s)", FaceCueInspectorTier.Expert);
					FaceCueInspector.Field(_muteOnStart, "Mute on Start", FaceCueInspectorTier.Advanced);
				}, gateOn: FaceCueInspectorTier.Advanced), gateOn: FaceCueInspectorTier.Advanced);
		}

		void DrawControls()
		{
			bool expanded = GetFold("Controls", false);
			FaceCueInspector.Section("Controls", ref expanded, () =>
			{
				var mic = target as LiveSpeakerMicrophone;
				using (new EditorGUI.DisabledScope(mic == null || mic.IsRecording))
					FaceCueInspector.Button("Start Recording", () => mic?.StartRecording());
				using (new EditorGUI.DisabledScope(mic == null || !mic.IsRecording))
					FaceCueInspector.Button("Stop Recording", () => mic?.StopRecording());
			}, gateOn: FaceCueInspectorTier.Expert);
			SetFold("Controls", expanded);
		}

		void DrawInternalStatus()
		{
			bool expanded = GetFold("InternalStatus", false);
			FaceCueInspector.Section("Internal Status", ref expanded, () =>
			{
				var mic = target as LiveSpeakerMicrophone;
				if (mic == null) return;

				FaceCueInspector.ReadOnlyTextRow("Recording",
					mic.IsRecording ? "● LIVE" : "—", FaceCueInspectorTier.Expert);
				FaceCueInspector.ReadOnlyTextRow("Active Device",
					string.IsNullOrEmpty(mic.ActiveDevice) ? "—" : mic.ActiveDevice,
					FaceCueInspectorTier.Expert);
			}, gateOn: FaceCueInspectorTier.Expert);
			SetFold("InternalStatus", expanded);
		}

		public override bool RequiresConstantRepaint()
		{
			if (!Application.isPlaying) return false;
			var mic = target as LiveSpeakerMicrophone;
			return mic != null && mic.IsRecording
				&& FaceCueInspector.IsComponentExpanded(mic) && GetFold("InternalStatus", false);
		}

		bool GetFold(string sectionKey, bool defaultValue)
			=> FaceCueInspector.GetFold(FaceCueInspector.FoldKey(FoldKeyPrefix, target, ".", sectionKey), defaultValue);

		void SetFold(string sectionKey, bool expanded)
			=> FaceCueInspector.SetFold(FaceCueInspector.FoldKey(FoldKeyPrefix, target, ".", sectionKey), expanded);
	}
}
#endif
