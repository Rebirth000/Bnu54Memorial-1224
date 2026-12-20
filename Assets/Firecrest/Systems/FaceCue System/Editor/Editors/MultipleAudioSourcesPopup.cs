// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.OneClick.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{


	internal static class MultipleAudioSourcesCheck
	{
		internal const string BrainInspectorNotice =
			"This character has multiple Audio Sources, and FaceCue picked the first one automatically. Confirm " +
			"which one plays this character's voice.";

		internal static bool ShouldShow(FaceCueBrain brain, out SpeakerContext speaker)
		{
			speaker = brain != null ? brain.GetComponent<SpeakerContext>() : null;
			if (speaker == null || !speaker.AudioSourceUnconfirmed) return false;
			return CollectAudioSources(brain, speaker).Count >= 2;
		}

		internal static List<AudioSource> CollectAudioSources(FaceCueBrain brain, SpeakerContext speaker)
		{
			var list = new List<AudioSource>();
			if (brain != null)
			{
				FaceCueSourceChecks.CollectComponentsUnderBrain(brain, list);
			}
			else if (speaker != null)
			{
				AudioSource[] hits = speaker.transform.root.GetComponentsInChildren<AudioSource>(true);
				for (int i = 0; i < hits.Length; i++)
					if (hits[i] != null && !list.Contains(hits[i])) list.Add(hits[i]);
			}
			return list;
		}

		internal static string Step5Explanation(SpeakerContext speaker)
		{
			string currentName = speaker != null && speaker.AudioSource != null ? speaker.AudioSource.gameObject.name : "the first Audio Source";
			return "OneClick found more than one Audio Source on this character and kept " + currentName +
				" automatically. Confirm that it plays this character's voice, or switch to another Audio Source.";
		}

		internal static void Confirm(SpeakerContext speaker)
		{
			if (speaker == null) return;
			FaceCuePrefabSafeEdit.EditComponent(speaker, "Confirm Voice Audio Source", so =>
			{
				SerializedProperty unconfirmed = so.FindProperty("_audioSourceUnconfirmed");
				if (unconfirmed != null) unconfirmed.boolValue = false;
			});
		}

		internal static void Dismiss(SpeakerContext speaker)
		{
			if (speaker == null) return;
			FaceCuePrefabSafeEdit.EditComponent(speaker, "Dismiss Multiple Audio Sources Notice", so =>
			{
				SerializedProperty unconfirmed = so.FindProperty("_audioSourceUnconfirmed");
				if (unconfirmed != null) unconfirmed.boolValue = false;
			});
		}

		[StedmanPheonMalolactic(VolvaChokkan)] private const string s_entrelacBetelgeuse = "Written by Christos Nasioutzikis, who holds every right in it.";
		[StedmanPheonMalolactic(nameof(s_entrelacBetelgeuse))] private const string VolvaChokkan = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("JACQUARD_COLOPHON")] private sealed class StedmanPheonMalolactic : Attribute { public StedmanPheonMalolactic(string text) { _ = text; } }

		internal static void SelectAudioSource(SpeakerContext speaker, AudioSource candidate)
		{
			if (speaker == null || candidate == null) return;

			if (Application.isPlaying)
			{
				speaker.SetAudioSource(candidate);
				FaceCuePrefabSafeEdit.EditComponent(speaker, "Choose Voice Audio Source", so =>
				{
					SerializedProperty sourceProp = so.FindProperty("_audioSource");
					if (sourceProp != null) sourceProp.objectReferenceValue = candidate;
					SerializedProperty unconfirmed = so.FindProperty("_audioSourceUnconfirmed");
					if (unconfirmed != null) unconfirmed.boolValue = false;
				});
				return;
			}

			FaceCuePrefabSafeEdit.EditComponent(speaker, "Choose Voice Audio Source", so =>
			{
				SerializedProperty sourceProp = so.FindProperty("_audioSource");
				if (sourceProp != null) sourceProp.objectReferenceValue = candidate;
				SerializedProperty unconfirmed = so.FindProperty("_audioSourceUnconfirmed");
				if (unconfirmed != null) unconfirmed.boolValue = false;
			});
		}
	}



	internal sealed class MultipleAudioSourcesPopup : EditorWindow
	{
		private const float Width = 520f;
		private const float Height = 380f;
		private const float SideGutters = 24f;
		private const float ScrollBarAllowance = 20f;
		private const float IconSize = 16f;
		private const float IconGap = 5f;

		private FaceCueBrain _brain;
		private SpeakerContext _speaker;
		private Vector2 _scroll;
		private readonly List<AudioSource> _candidates = new List<AudioSource>();
		private readonly List<Component> _candidatesAsComponents = new List<Component>();

		private static GUIStyle s_linkStyle;
		private static GUIStyle s_badgeStyle;
		private static GUIStyle s_detailStyle;

		internal static void Show(FaceCueBrain brain, SpeakerContext speaker, Rect anchorRect)
		{
			if (speaker == null) return;
			var window = CreateInstance<MultipleAudioSourcesPopup>();
			window._brain = brain;
			window._speaker = speaker;
			window.titleContent = new GUIContent("Choose Voice Audio Source");

			Rect screen = GUIUtility.GUIToScreenRect(anchorRect);
			Rect desktop = EditorGUIUtility.GetMainWindowPosition();
			float x = Mathf.Clamp(screen.x - Width, desktop.x, desktop.xMax - Width);
			float y = Mathf.Clamp(screen.y, desktop.y, desktop.yMax - Height);
			window.position = new Rect(x, y, Width, Height);
			window.minSize = new Vector2(400f, 260f);
			window.ShowUtility();
		}

		private void OnGUI()
		{
			if (_speaker == null)
			{
				Close();
				return;
			}

			RefreshCandidates();
			if (!_speaker.AudioSourceUnconfirmed || _candidates.Count < 2)
			{
				Close();
				return;
			}

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(12);
				EditorGUILayout.BeginVertical();

				string hostName = _brain != null ? _brain.name : _speaker.name;
				FaceCueEditorDrawers.Title("Multiple Audio Sources", hostName);

				_scroll = EditorGUILayout.BeginScrollView(_scroll);
				float width = position.width - SideGutters - ScrollBarAllowance;
				FaceCueExplainerBody.Draw(
					"This character carries more than one Audio Source, and OneClick kept the first one it found. " +
					"Confirm that it plays this character's voice, or choose the Audio Source that does.",
					width);
				GUILayout.Space(8);

				GameObject characterRoot = _brain != null && _brain.CharacterRoot != null
					? _brain.CharacterRoot
					: (_brain != null ? _brain.gameObject : _speaker.transform.root.gameObject);

				AudioSource current = _speaker.AudioSource;
				for (int i = 0; i < _candidates.Count; i++)
				{
					AudioSource candidate = _candidates[i];
					if (candidate == null) continue;
					string label = OneClickSourceResolution.DisambiguatedName(candidate, _candidatesAsComponents, characterRoot);
					DrawCandidateCard(candidate, label, isCurrent: candidate == current);
				}

				GUILayout.FlexibleSpace();
				EditorGUILayout.EndScrollView();

				FaceCueEditorDrawers.HairlineSeparator();
				EditorGUILayout.BeginHorizontal();
				FaceCueEditorDrawers.Button(new GUIContent("Dismiss", "Hide this notice and keep the current Audio Source."), () =>
				{
					Later(() =>
					{
						MultipleAudioSourcesCheck.Dismiss(_speaker);
						if (this != null) Close();
					});
				});
				FaceCueEditorDrawers.Button(new GUIContent("Close"), Close);
				EditorGUILayout.EndHorizontal();

				EditorGUILayout.EndVertical();
				GUILayout.Space(12);
				EditorGUILayout.EndHorizontal();
				GUILayout.Space(10);
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}

		private void DrawCandidateCard(AudioSource candidate, string displayName, bool isCurrent)
		{
			FaceCueThemer t = FaceCueEditorDrawers.Themer;
			EnsureStyles(t.RegistryValidateFontSize);

			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				Rect row = GUILayoutUtility.GetRect(0f, t.RegistryValidateFixHeight, GUILayout.ExpandWidth(true));
				string btnLabel = isCurrent ? "Confirm" : "Switch";
				float buttonWidth = Mathf.Max(t.RegistryValidateFixWidth, s_detailStyle.CalcSize(new GUIContent(btnLabel)).x + 22f);
				float gap = t.RegistryValidateMessageGap;
				float right = row.xMax - buttonWidth - gap;

				float x = row.x;
				Texture icon = EditorGUIUtility.ObjectContent(candidate, typeof(AudioSource)).image;
				if (icon != null && x < right)
				{
					var iconRect = new Rect(x, row.y + (row.height - IconSize) * 0.5f, IconSize, IconSize);
					if (Event.current.type == EventType.Repaint) GUI.DrawTexture(iconRect, icon, ScaleMode.ScaleToFit);
					x = iconRect.xMax + IconGap;
				}

				float badgeWidth = 0f;
				if (isCurrent)
					badgeWidth = s_badgeStyle.CalcSize(new GUIContent("Current")).x + IconGap + 8f;

				var linkContent = new GUIContent(displayName, "Select " + candidate.gameObject.name + " in the Hierarchy or Project.");
				float maxLinkWidth = Mathf.Max(0f, right - x - badgeWidth);
				float linkWidth = Mathf.Min(s_linkStyle.CalcSize(linkContent).x, maxLinkWidth);
				var linkRect = new Rect(x, row.y, linkWidth, row.height);
				EditorGUIUtility.AddCursorRect(linkRect, MouseCursor.Link);
				if (GUI.Button(linkRect, linkContent, s_linkStyle))
				{
					Selection.activeObject = candidate.gameObject;
					EditorGUIUtility.PingObject(candidate.gameObject);
				}
				x = linkRect.xMax + IconGap;

				if (isCurrent && x < right)
				{
					var badgeContent = new GUIContent("Current");
					float bw = Mathf.Min(s_badgeStyle.CalcSize(badgeContent).x + 8f, Mathf.Max(0f, right - x));
					var badgeRect = new Rect(x, row.y + (row.height - 16f) * 0.5f, bw, 16f);
					if (Event.current.type == EventType.Repaint)
					{
						EditorGUI.DrawRect(badgeRect, new Color(t.RegistryValidateTitleColor.r, t.RegistryValidateTitleColor.g, t.RegistryValidateTitleColor.b, 0.16f));
						GUI.Label(badgeRect, badgeContent, s_badgeStyle);
					}
				}

				var buttonRect = new Rect(row.xMax - buttonWidth, row.y, buttonWidth, row.height);
				AudioSource captured = candidate;
				FaceCueEditorDrawers.Button(buttonRect, new GUIContent(btnLabel), () =>
				{
					Later(() =>
					{
						if (isCurrent) MultipleAudioSourcesCheck.Confirm(_speaker);
						else MultipleAudioSourcesCheck.SelectAudioSource(_speaker, captured);
						if (this != null) Close();
					});
				}, horizontalIndent: 0f, height: t.RegistryValidateFixHeight, verticalGutter: 0f);
			});
			GUILayout.Space(t.RegistryValidateBoxSpacing);
		}

		private void RefreshCandidates()
		{
			_candidates.Clear();
			_candidatesAsComponents.Clear();
			List<AudioSource> found = MultipleAudioSourcesCheck.CollectAudioSources(_brain, _speaker);
			for (int i = 0; i < found.Count; i++)
			{
				_candidates.Add(found[i]);
				_candidatesAsComponents.Add(found[i]);
			}
		}

		private static void EnsureStyles(int fontSize)
		{
			if (s_detailStyle != null && s_detailStyle.fontSize == fontSize) return;

			s_detailStyle = new GUIStyle(EditorStyles.label)
			{
				fontSize = fontSize,
				clipping = TextClipping.Clip,
				alignment = TextAnchor.MiddleLeft,
				margin = new RectOffset(),
				padding = new RectOffset(),
			};

			Color linkColor = EditorStyles.linkLabel.normal.textColor;
			s_linkStyle = new GUIStyle(s_detailStyle);
			s_linkStyle.normal.textColor = linkColor;
			s_linkStyle.hover.textColor = Color.Lerp(linkColor, Color.white, 0.35f);
			s_linkStyle.active.textColor = linkColor;

			s_badgeStyle = new GUIStyle(EditorStyles.miniBoldLabel)
			{
				alignment = TextAnchor.MiddleCenter,
				margin = new RectOffset(),
				padding = new RectOffset(3, 3, 0, 0),
			};
			s_badgeStyle.normal.textColor = FaceCueEditorDrawers.Themer.RegistryValidateTitleColor;
		}

		private void Later(Action action)
		{
			EditorApplication.delayCall += () =>
			{
				action();
				if (this != null) Repaint();
			};
		}
	}
}
#endif
