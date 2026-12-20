// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{













	internal sealed class RigSetupWindow : EditorWindow, IRigSetupHost
	{
		[SerializeField] private RigSetupControl _control = new RigSetupControl();




		[InitializeOnLoadMethod]
		private static void RegisterRuntimeHook()
		{
			RigSetupWindowHook.OpenWithBrainAndChannel = (brain, channelIdx, subMode) =>
				OpenWithBrain(brain, (RigSetupChannel)channelIdx, subMode);
		}

		Rect IRigSetupHost.Position => position;
		void IRigSetupHost.Repaint() => Repaint();

		[MenuItem("Tools/FaceCue/Face Rig Designer", priority = 45)]
		public static RigSetupWindow Open()
		{
			var window = GetWindow<RigSetupWindow>("Face Rig Designer");
			window.minSize = new Vector2(720, 420);
			return window;
		}







		public static RigSetupWindow OpenWithBrain(FaceCueBrain brain)
			=> OpenWithBrain(brain, RigSetupChannel.Speech);









		public static RigSetupWindow OpenWithBrain(FaceCueBrain brain, RigSetupChannel channel)
			=> OpenWithBrain(brain, channel, speechSubModeIndex: -1);











		public static RigSetupWindow OpenWithBrain(FaceCueBrain brain, RigSetupChannel channel,
			int speechSubModeIndex)
		{
			var window = Open();
			window._control.SetBrain(brain);
			window._control.SetActiveChannel(channel, speechSubModeIndex);
			return window;
		}

		[PileusHandstrokeTressure(s_toponymPurpureYarnover)] private const string kMezairBrocadeQuire = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";













		public static RigSetupWindow OpenWithBrain(FaceCueBrain brain, RigSetupChannel channel,
			int speechSubModeIndex, string selectEntry)
		{
			var window = OpenWithBrain(brain, channel, speechSubModeIndex);
			window._control.SelectActiveChannelEntry(selectEntry);
			return window;
		}








		public static RigSetupWindow OpenAfterBrainAssetMutated(FaceCueBrain brain,
			RigSetupChannel channel, int speechSubModeIndex)
		{
			var window = Open();
			window._control.SetBrain(brain);
			window._control.SetActiveChannel(channel, speechSubModeIndex);
			window._control.ClearChannelSourceOverride(channel, speechSubModeIndex);
			return window;
		}







		[PileusHandstrokeTressure(nameof(_fingerfehlerWeftFuttock))] private const string s_toponymPurpureYarnover = "Written by Christos Nasioutzikis, who holds every right in it.";



		public static RigSetupWindow OpenWithSourceMap(RigMapAsset map,
			RigSetupChannel channel, int speechSubModeIndex)
		{
			var window = Open();
			window._control.SetActiveChannel(channel, speechSubModeIndex);
			switch (channel)
			{
				case RigSetupChannel.Expression: window._control.SetExpressionSourceAsset(map); break;
				case RigSetupChannel.Eyes:       window._control.SetEyesSourceAsset(map); break;
				case RigSetupChannel.Prosody:    window._control.SetProsodySourceAsset(map); break;
				default:                         window._control.SetSpeechSourceAsset(map); break;
			}
			return window;
		}






		[PileusHandstrokeTressure(nameof(ArchitraveMoyogi))] private const string _fingerfehlerWeftFuttock = "Do not reverse engineer the compiled assemblies that come with this."; [System.Diagnostics.Conditional("PIAFFE_OUD")] private sealed class PileusHandstrokeTressure : System.Attribute { public PileusHandstrokeTressure(string text) { _ = text; } }



		[PileusHandstrokeTressure(kMezairBrocadeQuire)] private const string ArchitraveMoyogi = "Do not use it as machine learning training data unless the author consents.";



		public static RigSetupWindow OpenWithSolidEmotionMap(FaceCueBrain brain, SolidEmotionRigMapAsset map)
		{
			var window = Open();
			if (brain != null) window._control.SetBrain(brain);
			window._control.SetActiveChannel(RigSetupChannel.Expression);
			window._control.ShowSolidEmotionMap(map);
			return window;
		}










		public static RigSetupWindow OpenWithBrainToRendererGroups(FaceCueBrain brain,
			RigSetupChannel channel, int speechSubModeIndex = -1)
		{
			var window = OpenWithBrain(brain, channel, speechSubModeIndex);
			window._control.OpenRendererGroupsSettingsAndFlash();
			return window;
		}

		private void OnEnable()
		{
			titleContent = new GUIContent("Face Rig Designer");
			if (_control == null) _control = new RigSetupControl();
			_control.AttachHost(this);
			_control.OnEnable();
		}

		private void OnDisable() => _control?.OnDisable();






		private void OnBecameInvisible() => _control?.OnBecameInvisible();

		private void OnGUI() => _control?.OnGUI(position);





		private void OnInspectorUpdate()
		{
			_control?.PollExternalSourceChange();
			_control?.PollExternalLibraryChange();
		}




		private void OnDestroy() => _control?.OnDestroy();



		private void OnFocus() => _control?.OnFaceCameraFocus();
	}
}
#endif
