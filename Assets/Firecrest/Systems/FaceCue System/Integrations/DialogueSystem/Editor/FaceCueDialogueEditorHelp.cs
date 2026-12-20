// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







#if UNITY_EDITOR && FACECUE_DIALOGUE_SYSTEM_UITK_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using PixelCrushers.DialogueSystem;
using PixelCrushers.DialogueSystem.DialogueEditor;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Firecrest.Systems.FaceCue.Integrations.DialogueSystem
{
	[InitializeOnLoad]
	internal static class FaceCueDialogueEditorHelp
	{
		internal const string BoxName = "facecue-dialogue-editor-help";

		private const string Title = "FaceCue (Experimental)";
		private const string ShownLabel = "Shown to the Player";

		private static readonly Color CleanStripe = new Color(0.36f, 0.72f, 0.40f);
		private static readonly Color WarningStripe = new Color(0.96f, 0.76f, 0.22f);


		private const double LookInterval = 0.1;
		private const double FindInterval = 1.0;

		private static DialogueDatabaseEditorWindow _window;
		private static ConversationInspector _inspector;
		private static VisualElement _box;
		private static Label _shown;
		private static VisualElement _warningList;
		private static readonly List<string> _warnings = new List<string>();
		private static double _nextLook;
		private static double _nextFind;
		private static int _shownConversation = int.MinValue;
		private static int _shownEntry = int.MinValue;
		private static string _shownText;
		private static bool _hasContent;

		static FaceCueDialogueEditorHelp()
		{
			EditorApplication.update += Tick;
		}

		internal static bool IsShown => _box != null && _box.parent != null && _box.parent == _inspector;

		internal static string ShownText => _shown != null && IsShown ? _shown.text : null;

		private static void Tick()
		{
			double now = EditorApplication.timeSinceStartup;
			if (now < _nextLook) return;
			_nextLook = now + LookInterval;

			if (_window == null)
			{
				if (now < _nextFind) return;
				_nextFind = now + FindInterval;
				if (!EditorWindow.HasOpenInstances<DialogueDatabaseEditorWindow>()) return;
				DialogueDatabaseEditorWindow[] open = Resources.FindObjectsOfTypeAll<DialogueDatabaseEditorWindow>();
				if (open.Length == 0) return;
				_window = open[0];
				_inspector = null;
			}

			if (_inspector == null || _inspector.panel == null)
			{
				_inspector = _window.rootVisualElement.Q<ConversationInspector>();
				if (_inspector == null) return;
			}

			Refresh();
		}

		internal static void RefreshNow()
		{
			_nextLook = 0;
			_nextFind = 0;
			Tick();
		}

		private static void Refresh()
		{
			DialogueEntry entry = SelectedEntry(out int conversationId, out int entryId);
			if (entry == null)
			{
				_box?.RemoveFromHierarchy();
				_shownConversation = int.MinValue;
				return;
			}

			EnsureBox();
			string text = entry.DialogueText;
			if (conversationId != _shownConversation || entryId != _shownEntry || !ReferenceEquals(text, _shownText))
			{
				_shownConversation = conversationId;
				_shownEntry = entryId;
				_shownText = text;
				Fill(text);
			}


			if (!_hasContent) _box.RemoveFromHierarchy();
			else if (_box.parent != _inspector) _inspector.Insert(0, _box);
		}

		private static void Fill(string text)
		{
			string cleaned = FaceCueDisplayText.CleanDefault(new FaceCueDisplayLine
			{
				Text = text,
				Kind = DisplayTextKind.Subtitle,
				Options = new TagStripOptions { AlsoKeep = KeepTagsInOpenScenes() },
			});
			_shown.text = cleaned ?? string.Empty;
			ShowWarnings(text);
			_hasContent = !string.IsNullOrEmpty(text) && (!ReferenceEquals(cleaned, text) || _warnings.Count > 0);
			_box.style.borderLeftColor = _warnings.Count > 0 ? WarningStripe : CleanStripe;
		}

		private static void ShowWarnings(string text)
		{
			_warnings.Clear();
			_warningList.Clear();
			try
			{
				FaceCueTranscriptCheck.GetWarnings(text, _warnings);
			}
			catch (Exception e)
			{

				_warnings.Clear();
				Debug.LogException(e);
			}
			for (int i = 0; i < _warnings.Count; i++)
				_warningList.Add(new HelpBox(_warnings[i], HelpBoxMessageType.Warning));
		}

		internal static int WarningCount => IsShown ? _warningList.childCount : 0;


		private static DialogueEntry SelectedEntry(out int conversationId, out int entryId)
		{
			conversationId = -1;
			entryId = -1;
			DialogueDatabase database = _window.Database;
			DialogueDatabaseEditorWindow.ConversationsPanelState state = _window.ConversationsState;
			if (database == null || state == null || state.selectedEntryIDs == null || state.selectedEntryIDs.Count != 1)
				return null;
			conversationId = state.selectionConversationID;
			entryId = state.selectedEntryIDs[0];
			return database.GetDialogueEntry(conversationId, entryId);
		}

		private static void EnsureBox()
		{
			if (_box != null) return;
			_box = new VisualElement { name = BoxName };
			_box.style.marginTop = 4;
			_box.style.marginBottom = 6;
			_box.style.paddingLeft = 6;
			_box.style.paddingRight = 6;
			_box.style.paddingTop = 4;
			_box.style.paddingBottom = 4;
			_box.style.borderLeftWidth = 2;

			var title = new Label(Title);
			title.style.unityFontStyleAndWeight = FontStyle.Bold;
			_box.Add(title);

			var label = new Label(ShownLabel);
			label.style.marginTop = 2;
			label.style.opacity = 0.7f;
			_box.Add(label);

			_shown = new Label { enableRichText = false };
			_shown.style.whiteSpace = WhiteSpace.Normal;
			_box.Add(_shown);

			_warningList = new VisualElement();
			_warningList.style.marginTop = 4;
			_box.Add(_warningList);
		}


		private static IReadOnlyList<string> KeepTagsInOpenScenes()
		{

#if UNITY_6000_6_OR_NEWER
			var manager = UnityEngine.Object.FindAnyObjectByType<FaceCueDialogueSystemIntegrationManager>();
#elif UNITY_2023_1_OR_NEWER
			var manager = UnityEngine.Object.FindFirstObjectByType<FaceCueDialogueSystemIntegrationManager>();
#else
			var manager = UnityEngine.Object.FindObjectOfType<FaceCueDialogueSystemIntegrationManager>();
#endif
			return manager != null ? manager.KeepTags : null;
		}
	}
}
#endif
