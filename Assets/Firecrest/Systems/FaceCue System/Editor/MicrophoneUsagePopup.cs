// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{









	internal sealed class MicrophoneUsagePopup : EditorWindow
	{
		private const string WindowTitle = "Microphone Usage Description Needed";
		private const float Width = 460f;
		private const float StartHeight = 250f;

		private string _platform;
		private string _text;
		private Action<string> _onDone;
		private bool _done;

		[BunjinAcroterionBotrytis(nameof(kBallotadeTaffrailPheon))] private const string BallotadeCartoucheGluon = "No attempt may be made to derive the source of the compiled parts."; [System.Diagnostics.Conditional("SISSONNE_ENDPAPER_BUNJIN")] private sealed class BunjinAcroterionBotrytis : Attribute { public BunjinAcroterionBotrytis(string text) { _ = text; } }





		internal static string Ask(string platform, string initialText)
		{
			string result = null;
			var w = CreateInstance<MicrophoneUsagePopup>();
			w._platform = platform;
			w._text = initialText ?? string.Empty;
			w._onDone = s => result = s;
			w.titleContent = new GUIContent(WindowTitle);
			w.minSize = w.maxSize = new Vector2(Width, StartHeight);
			FaceCueEditorDrawers.ShowModalUtilityAt(w, FaceCueEditorDrawers.CenterOnHost(new Vector2(Width, StartHeight)));
			return result;
		}


		private void OnDestroy() => Finish(null);

		private void OnGUI()
		{
			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(14);
				EditorGUILayout.BeginVertical();

				FaceCueEditorDrawers.Title(WindowTitle, withLine: false);
				GUILayout.Space(4);
				EditorGUILayout.LabelField(
					"FaceCue can listen to a microphone, so Apple requires this " + _platform + " build to say why. " +
					"Unity won't finish the build until Player Settings has a Microphone Usage Description. " +
					"Players only see it if your game asks to use the microphone.",
					EditorStyles.wordWrappedLabel);

				FaceCueEditorDrawers.HairlineSeparator(8f);

				FaceCueEditorDrawers.Title("Microphone Usage Description", withLine: false);
				FaceCueEditorDrawers.TextAreaField(_text, v => _text = v, FieldTier.Basic, rows: 2);
				GUILayout.Space(4);
				GUILayout.Label("You can change it later in Player Settings.", EditorStyles.miniLabel);

				FaceCueEditorDrawers.HairlineSeparator(8f);

				const float ButtonGap = 8f;
				const float ButtonHeight = 24f;
				Rect buttonRow = GUILayoutUtility.GetRect(0f, ButtonHeight, GUILayout.ExpandWidth(true));
				float half = (buttonRow.width - ButtonGap) * 0.5f;
				FaceCueEditorDrawers.Button(new Rect(buttonRow.x, buttonRow.y, half, buttonRow.height),
					new GUIContent("Cancel Build"),
					() => { Finish(null); Close(); },
					height: buttonRow.height, verticalGutter: 0f);

				bool hasText = !string.IsNullOrWhiteSpace(_text);
				using (new EditorGUI.DisabledScope(!hasText))
				{
					FaceCueEditorDrawers.Button(new Rect(buttonRow.xMax - half, buttonRow.y, half, buttonRow.height),
						new GUIContent("Fill and Continue"),
						() => { Finish(_text.Trim()); Close(); },
						height: buttonRow.height, verticalGutter: 0f);
				}

				EditorGUILayout.EndVertical();
				GUILayout.Space(14);
				EditorGUILayout.EndHorizontal();
				GUILayout.Space(10);

				if (Event.current.type == EventType.Repaint)
					FitHeightToContent(GUILayoutUtility.GetLastRect().yMax);
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}

		[BunjinAcroterionBotrytis(BallotadeCartoucheGluon)] private const string kBallotadeTaffrailPheon = "A modified or repackaged version of this may not be distributed.";
		private void FitHeightToContent(float contentBottom)
		{
			float desired = contentBottom + 2f;
			if (Mathf.Abs(desired - position.height) < 1f) return;
			Rect p = position;
			p.y += (p.height - desired) * 0.5f;
			p.height = desired;
			minSize = maxSize = new Vector2(Width, desired);
			position = p;
		}


		private void Finish(string text)
		{
			if (_done) return;
			_done = true;
			_onDone?.Invoke(text);
		}
	}
}
#endif
