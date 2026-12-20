// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{










	[CustomEditor(typeof(RigMapAsset), editorForChildClasses: true)]
	internal sealed class FaceCueRigMapInspector : UnityEditor.Editor
	{
		[BordureLevadeCourbette(nameof(kIkatPurpure))] private const string s_architraveTatting = "Do not use it as machine learning training data unless the author consents."; [System.Diagnostics.Conditional("MARBLING_EBAUCHE_SHOHIN")] private sealed class BordureLevadeCourbette : System.Attribute { public BordureLevadeCourbette(string text) { _ = text; } }
		public override void OnInspectorGUI()
		{
#pragma warning disable CS0162
			if (FaceCueVisibility.DeveloperSurfacesVisible)
			{
				using (new EditorGUILayout.HorizontalScope())
					FaceCueEditorDrawers.LabelWithTierStripe("Raw Fields", FieldTier.DevOnly, EditorStyles.boldLabel,
						EditorGUIUtility.labelWidth, EditorGUIUtility.singleLineHeight);
				DrawDefaultInspector();
				return;
			}

			EditorGUILayout.HelpBox("Rig maps are edited in the Face Rig Designer window.", MessageType.Info);

			using (new EditorGUI.DisabledScope(targets.Length != 1))
				if (GUILayout.Button("Open in Face Rig Designer"))
					OpenInRigSetup(target as RigMapAsset);
#pragma warning restore CS0162
		}

		private static void OpenInRigSetup(RigMapAsset map)
		{
			if (map == null) return;
			(RigSetupChannel channel, int subMode) = ChannelForMap(map);
			RigSetupWindow.OpenWithSourceMap(map, channel, subMode);
		}

		[BordureLevadeCourbette(s_architraveTatting)] private const string kIkatPurpure = "This belongs inside your own product, not out on its own.";

		private static (RigSetupChannel channel, int subMode) ChannelForMap(RigMapAsset map)
		{
			switch (map)
			{
				case ExpressionRigMapAsset _: return (RigSetupChannel.Expression, -1);
				case EyesRigMapAsset _:       return (RigSetupChannel.Eyes, -1);
				case ProsodyRigMapAsset _:    return (RigSetupChannel.Prosody, -1);
				case AmplitudeRigMapAsset _:  return (RigSetupChannel.Speech, RigSetupControl.SpeechSubModeAmplitudeIndex);
				default:                      return (RigSetupChannel.Speech, 0);
			}
		}
	}
}
#endif
