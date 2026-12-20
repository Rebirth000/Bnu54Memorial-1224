// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if FACECUE_OVRLIPSYNC && UNITY_EDITOR
using System.Globalization;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{








	/// <summary>
	/// Themed custom editor for <see cref="MetaVisemeSource"/>. Groups the inherited
	/// OVRLipSync recognizer settings under one Section and surfaces the live per-frame
	/// viseme weights, recognizer frame counter, and audio state under a diagnostics Section.
	/// </summary>
	[CustomEditor(typeof(MetaVisemeSource))]
	public class MetaVisemeSourceEditor : UnityEditor.Editor
	{
		const string FoldKeyPrefix = "FaceCueEditor.MetaVisemeSource.";

		public override void OnInspectorGUI()
		{
			serializedObject.Update();
			FaceCueEditorDrawers.BeginThemedInspector(target.GetInstanceKey(), cull: false);
			try
			{
				FaceCueEditorDrawers.WindowHeader("Meta Viseme Source",
					"Reads Meta's OVRLipSync and streams live visemes to the face");

				FaceCueEditorDrawers.BodyOrPlaceholder(() =>
				{
					DrawRecognizerSettings();
					DrawLiveState();
				});
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector();
			}
			serializedObject.ApplyModifiedProperties();
		}

		#region Recognizer Settings




		void DrawRecognizerSettings()
		{
			bool expanded = GetFold("Settings", false);
			FaceCueEditorDrawers.Section("OVRLipSync Settings", ref expanded, () =>
			{
				var prop = serializedObject.GetIterator();
				bool enterChildren = true;
				while (prop.NextVisible(enterChildren))
				{
					enterChildren = false;
					if (prop.propertyPath == "m_Script") continue;
					FaceCueEditorDrawers.Field(prop, prop.displayName, FieldTier.Advanced);
				}
			}, gateOn: FieldTier.Advanced);
			SetFold("Settings", expanded);
		}

		#endregion

		#region Live State

		void DrawLiveState()
		{
			bool expanded = GetFold("LiveState", false);
			FaceCueEditorDrawers.Section("Live State", ref expanded, DrawLiveStateBody);
			SetFold("LiveState", expanded);
		}

		void DrawLiveStateBody()
		{
			var src = target as MetaVisemeSource;
			if (src == null) return;

			if (!Application.isPlaying)
			{
				FaceCueEditorDrawers.InfoBox(
					"Enter Play mode to see live viseme weights.",
					MessageType.Info, FieldTier.Basic);
				return;
			}

			FaceCueEditorDrawers.ReadOnlyTextRow("Active", src.IsActive.ToString(), FieldTier.Basic);

			var audio = src.audioSource;
			FaceCueEditorDrawers.ReadOnlyTextRow("Audio Source Playing",
				audio != null ? audio.isPlaying.ToString() : "no audio source", FieldTier.Basic);










			SpeakerContext speaker = src.GetComponentInParent<SpeakerContext>();
			FaceCueEditorDrawers.ReadOnlyTextRow("Speaker Mic Backed",
				speaker != null ? speaker.IsMicBacked.ToString() : "no speaker context in parents",
				FieldTier.Basic);
			FaceCueEditorDrawers.ReadOnlyTextRow("Silence Output",
				src.SilenceOutput.ToString(), FieldTier.Basic);
			FaceCueEditorDrawers.ReadOnlyTextRow("Audio Loopback (audible)",
				src.audioLoopback.ToString(), FieldTier.Basic);
			FaceCueEditorDrawers.ReadOnlyTextRow("Audio Source Muted",
				audio != null ? audio.mute.ToString() : "no audio source", FieldTier.Basic);







			FaceCueEditorDrawers.ReadOnlyTextRow("Skip Audio Source",
				src.skipAudioSource ? "Yes, bypassing silencing" : "No", FieldTier.Basic);
			FaceCueEditorDrawers.ReadOnlyTextRow("Callback Feed # (must climb)",
				src.CallbackFeedCount.ToString(), FieldTier.Basic);
			FaceCueEditorDrawers.ReadOnlyTextRow("Last Callback Peak",
				src.LastCallbackPeak.ToString("F3", CultureInfo.InvariantCulture), FieldTier.Basic);

			var frame = src.GetCurrentPhonemeFrame();
			FaceCueEditorDrawers.ReadOnlyTextRow("Recognizer Frame #",
				frame.frameNumber.ToString(), FieldTier.Basic);
			FaceCueEditorDrawers.ReadOnlyTextRow("Laughter",
				frame.laughterScore.ToString("F2", CultureInfo.InvariantCulture), FieldTier.Basic);



			var labels = src.ModelVisemeLabels;
			int count = Mathf.Min(frame.Visemes.Length, labels.Count);
			for (int i = 0; i < count; i++)
				FaceCueEditorDrawers.ProgressBar(frame.Visemes[i],
					labels[i] + "   " + frame.Visemes[i].ToString("F2", CultureInfo.InvariantCulture));
		}

		#endregion

		#region Fold state

		bool GetFold(string key, bool defaultValue)
			=> FaceCueSectionState.GetFold(FaceCueSectionState.Key(FoldKeyPrefix, target.GetInstanceKey(), ".", key), defaultValue);

		void SetFold(string key, bool expanded)
			=> FaceCueSectionState.SetFold(FaceCueSectionState.Key(FoldKeyPrefix, target.GetInstanceKey(), ".", key), expanded);

		#endregion


		public override bool RequiresConstantRepaint()
		{
			if (!Application.isPlaying) return false;
			var src = target as MetaVisemeSource;
			return src != null && src.IsActive
				&& FaceCueEditorDrawers.IsComponentExpanded(src) && GetFold("LiveState", false);
		}
	}
}
#endif
