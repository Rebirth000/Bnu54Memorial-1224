// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// Themed CustomEditor for FmodMicrophone. The Device dropdown lists the
// microphones FMOD itself sees, from FMOD for Unity's editor system outside
// play and from the game's FMOD during it, and the buttons call the
// component's public methods.

#if UNITY_EDITOR && FACECUE_FMOD
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.Integrations.Fmod;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Examples.Editor
{
	/// <summary>
	/// Custom editor for <see cref="FmodMicrophone"/>: its fields, a microphone picker that lists what FMOD sees, a
	/// button for each of its methods, and what the microphone is doing while the game runs.
	/// </summary>
	[CustomEditor(typeof(FmodMicrophone))]
	public class FmodMicrophoneEditor : UnityEditor.Editor
	{
		private const string Intro =
			"Records a microphone through FMOD and has this character follow it, for a game whose sound plays through " +
			"FMOD. It works whether Unity's built-in audio is on or off.\n\n" +
			"While the game runs, the buttons below start, pause, resume and stop it. Each button calls one public " +
			"method of this component.";

		private static readonly GUIContent StartButton = new GUIContent("Start Microphone",
			"Records the chosen microphone, and the character follows it.");
		private static readonly GUIContent PauseButton = new GUIContent("Pause",
			"The character stops following the microphone while it stays open, as push-to-talk does while the key is up.");
		private static readonly GUIContent ResumeButton = new GUIContent("Resume",
			"The character follows the microphone again.");
		private static readonly GUIContent StopButton = new GUIContent("Stop Microphone",
			"Stops the microphone.");

		private const string StateTip = "What the microphone is doing now.";
		private const string ProblemTip = "Why the microphone is not recording. The Console says how to fix it.";
		private const string InUseTip = "The microphone the character follows now.";

		private SerializedProperty _bridge;
		private SerializedProperty _deviceName;
		private SerializedProperty _deviceGuid;
		private SerializedProperty _showSystemAudio;
		private SerializedProperty _startOnEnable;

		private readonly List<FmodMicrophoneDevice> _devices = new List<FmodMicrophoneDevice>();
		private double _lastRefresh = -10.0;
		private bool _listedSystemAudio;

		private void OnEnable()
		{
			_bridge = serializedObject.FindProperty("bridge");
			_deviceName = serializedObject.FindProperty("_deviceName");
			_deviceGuid = serializedObject.FindProperty("_deviceGuid");
			_showSystemAudio = serializedObject.FindProperty("_showSystemAudio");
			_startOnEnable = serializedObject.FindProperty("_startOnEnable");
		}

		// a microphone plugged in or out shows within two seconds, without a button to press
		private void RefreshDevices()
		{
			bool wanted = _showSystemAudio.boolValue;
			if (EditorApplication.timeSinceStartup - _lastRefresh < 2.0 && wanted == _listedSystemAudio) return;
			_lastRefresh = EditorApplication.timeSinceStartup;
			_listedSystemAudio = wanted;
			try
			{
				if (Application.isPlaying)
				{
					FaceCueFmodBridge.GetMicrophones(_devices, wanted);
				}
				else if (FMODUnity.EditorUtils.System.getCoreSystem(out FMOD.System core) == FMOD.RESULT.OK)
				{
					FaceCueFmodBridge.GetMicrophones(core, _devices, wanted);
				}
				else
				{
					_devices.Clear();
				}
			}
			catch (Exception)
			{
				// FMOD's editor system can be unavailable while FMOD for Unity reloads, and the list waits for the next look
				_devices.Clear();
			}
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();
			FaceCueInspector.BeginThemedInspector(target, cull: false);
			try
			{
				FaceCueInspector.WindowHeader("FMOD Microphone",
					"Example of following a microphone through the FaceCue FMOD Bridge");

				FaceCueInspector.BodyOrPlaceholder(() =>
				{
					FaceCueInspector.InfoBox(Intro, MessageType.Info);
					DrawReferences();
					DrawDevice();
					DrawMicrophone();
				});
			}
			finally
			{
				FaceCueInspector.EndThemedInspector();
			}
			serializedObject.ApplyModifiedProperties();
		}

		private void DrawReferences()
		{
			FaceCueInspector.Title("References", null, () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					FaceCueInspector.Field(_bridge, "Bridge", FaceCueInspectorTier.Basic);
				}));
		}

		private void DrawDevice()
		{
			FaceCueInspector.Title("Device", "The microphone to record from", () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					RefreshDevices();

					// the first entry is the system's default, stored as an empty name. a chosen microphone that is not
					// connected now stays in the list, so choosing nothing else keeps it
					string savedName = _deviceName.stringValue;
					string savedGuid = _deviceGuid.stringValue;
					int current = 0;
					var options = new List<string> { "(System Default)" };
					for (int i = 0; i < _devices.Count; i++)
					{
						options.Add(_devices[i].Name);
						if (current == 0 && Matches(_devices[i], savedName, savedGuid)) current = i + 1;
					}
					bool missing = current == 0 && !string.IsNullOrEmpty(savedName);
					if (missing)
					{
						options.Add(savedName + " (Not Connected)");
						current = options.Count - 1;
					}

					FaceCueInspector.IntDropdownField("Device", options.ToArray(),
						() => current,
						picked =>
						{
							if (picked == current) return;
							// applied here, the themed list can call back after this draw's Apply
							serializedObject.Update();
							if (picked == 0)
							{
								_deviceName.stringValue = "";
								_deviceGuid.stringValue = "";
							}
							else if (picked - 1 < _devices.Count)
							{
								_deviceName.stringValue = _devices[picked - 1].Name ?? "";
								_deviceGuid.stringValue = _devices[picked - 1].Guid.ToString();
							}
							serializedObject.ApplyModifiedProperties();
						},
						FaceCueInspectorTier.Basic, tooltip: _deviceName.tooltip);

					FaceCueInspector.Field(_showSystemAudio, "Show System Audio", FaceCueInspectorTier.Basic);
					FaceCueInspector.Field(_startOnEnable, "Start On Enable", FaceCueInspectorTier.Basic);
				}));
		}

		private static bool Matches(FmodMicrophoneDevice device, string name, string guid)
		{
			if (!string.IsNullOrEmpty(guid) && Guid.TryParse(guid, out Guid wanted) && wanted != Guid.Empty)
				return device.Guid == wanted;
			return !string.IsNullOrEmpty(name) && device.Name == name;
		}

		private void DrawMicrophone()
		{
			var microphone = (FmodMicrophone)target;
			FaceCueInspector.Title("Microphone", "What it is doing now", () =>
				FaceCueInspector.HeadlessBox(() =>
				{
					DrawReadout(microphone);
					using (new EditorGUI.DisabledScope(!Application.isPlaying))
					{
						FaceCueInspector.Button(StartButton, () => microphone.StartMicrophone());
						FaceCueInspector.Button(PauseButton, () => microphone.PauseMicrophone());
						FaceCueInspector.Button(ResumeButton, () => microphone.ResumeMicrophone());
						FaceCueInspector.Button(StopButton, () => microphone.StopMicrophone());
					}
				}));
		}

		// read from the bridge as it is this frame
		private static void DrawReadout(FmodMicrophone microphone)
		{
			if (!Application.isPlaying)
			{
				FaceCueInspector.ReadOnlyTextRow("State", "Enter Play Mode", FaceCueInspectorTier.Basic, StateTip);
				return;
			}
			if (microphone.bridge == null)
			{
				FaceCueInspector.ReadOnlyTextRow("State", "No Bridge", FaceCueInspectorTier.Basic, StateTip);
				return;
			}

			FaceCueInspector.ReadOnlyTextRow("State", StateName(microphone.State), FaceCueInspectorTier.Basic, StateTip);
			if (microphone.State != MicrophoneState.Stopped)
			{
				string name = microphone.bridge.MicrophoneDevice.Name;
				FaceCueInspector.ReadOnlyTextRow("In Use", string.IsNullOrEmpty(name) ? "(System Default)" : name,
					FaceCueInspectorTier.Basic, InUseTip);
			}
			if (microphone.Problem != MicrophoneProblem.None)
				FaceCueInspector.ReadOnlyTextRow("Problem", ProblemName(microphone.Problem), FaceCueInspectorTier.Basic, ProblemTip);
		}

		private static string StateName(MicrophoneState state)
		{
			switch (state)
			{
				case MicrophoneState.Recording: return "Recording";
				case MicrophoneState.Following: return "Following the Game's Recording";
				case MicrophoneState.Paused: return "Paused";
				case MicrophoneState.WaitingForDevice: return "Waiting for the Microphone";
				default: return "Stopped";
			}
		}

		private static string ProblemName(MicrophoneProblem problem)
		{
			switch (problem)
			{
				case MicrophoneProblem.NotFound: return "Not Found";
				case MicrophoneProblem.Lost: return "Disconnected";
				case MicrophoneProblem.InUseByGame: return "In Use by the Game";
				case MicrophoneProblem.NoPermission: return "No Permission";
				case MicrophoneProblem.DidNotStart: return "Did Not Start";
				case MicrophoneProblem.NoLongerGivingAudio: return "No Longer Giving Audio";
				default: return problem.ToString();
			}
		}

		public override bool RequiresConstantRepaint()
		{
			return Application.isPlaying && FaceCueInspector.IsComponentExpanded(target);
		}
	}
}
#endif
