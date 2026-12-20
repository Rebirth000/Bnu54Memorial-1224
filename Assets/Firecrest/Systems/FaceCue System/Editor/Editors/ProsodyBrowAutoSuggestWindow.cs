// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using Firecrest.Systems.FaceCue.Editor;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{










	internal sealed class ProsodyBrowAutoSuggestWindow : EditorWindow
	{
		private const int SourceComposer = 0;
		private const int SourceCustom = 1;

		[SerializeField] private ProsodyDriver _target;
		[SerializeField] private int _source = SourceComposer;
		[SerializeField] private string _customClipPath = "";



		[NonSerialized] private AudioClip _cachedClip;
		[NonSerialized] private bool _cachedValid;
		[NonSerialized] private bool _cachedEnergy;
		[NonSerialized] private float _cachedThreshold;
		[NonSerialized] private float _cachedSpan;
		[NonSerialized] private float _cachedSensitivity;


		[VolteVarietal(backstrokeHokidachi)] private const string s_chokkanSkein = "The binaries alongside this code are not to be disassembled.";
		internal static void Open(ProsodyDriver target)
		{
			var window = GetWindow<ProsodyBrowAutoSuggestWindow>(true, "Auto-suggest Brow Settings", true);
			window._target = target;
			window.minSize = new Vector2(420f, 280f);
			window._source = window.ComposerAvailable(out _, out _) ? SourceComposer : SourceCustom;
			window._cachedClip = null;
			window.Show();
		}

		private void OnGUI()
		{
			FaceCueDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				FaceCueDrawers.WindowHeader("Auto-Suggest Brow Settings",
					"Populate the brow threshold and span from a sample clip of this character.");

				if (_target == null)
				{
					FaceCueDrawers.InfoBox("No prosody driver to populate. Reopen from the driver inspector.",
						MessageType.Warning);
					return;
				}

				GUILayout.Space(8);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(12);
				EditorGUILayout.BeginVertical();

				DrawBody();

				EditorGUILayout.EndVertical();
				GUILayout.Space(12);
				EditorGUILayout.EndHorizontal();
				GUILayout.Space(8);
			}
			finally
			{
				FaceCueDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}

		private void DrawBody()
		{
			FaceCueDrawers.InfoBox(
				"These settings can be populated with suggestions based on a clip of the character. " +
				"Use the clip loaded in the Cue Clip Composer, or a custom one. It's measured from the " +
				"audio itself, no bake required.",
				MessageType.None);

			bool composerAvail = ComposerAvailable(out string composerReason, out AudioClip composerClip);

			GUILayout.Space(6);
			DrawSourceToggles(composerAvail);
			GUILayout.Space(4);

			AudioClip clip = _source == SourceComposer
				? DrawComposerPanel(composerAvail, composerReason, composerClip)
				: DrawCustomPanel();



			bool energy = CurrentSignalIsEnergy();
			if (!ReferenceEquals(clip, _cachedClip) || energy != _cachedEnergy)
			{
				_cachedClip = clip;
				_cachedEnergy = energy;
				RecomputeSuggestion(clip, energy);
			}

			GUILayout.Space(8);
			DrawApply();
		}



		private void DrawSourceToggles(bool composerAvail)
		{
			var row = FaceCueDrawers.SegmentCellRow();
			float half = Mathf.Floor(row.width * 0.5f);
			var composerCell = new Rect(row.x, row.y, half, row.height);
			var customCell = new Rect(row.x + half, row.y, row.width - half, row.height);

			using (new EditorGUI.DisabledScope(!composerAvail))
			{
				if (FaceCueDrawers.SegmentCell(composerCell, "Composer Clip",
						"Use the clip currently loaded in the Cue Clip Composer.",
						on: _source == SourceComposer, roundLeft: true, roundRight: false)
					&& composerAvail)
					_source = SourceComposer;
			}

			if (FaceCueDrawers.SegmentCell(customCell, "Custom Clip",
					"Use a custom clip of this character.",
					on: _source == SourceCustom, roundLeft: false, roundRight: true))
				_source = SourceCustom;
		}



		private AudioClip DrawComposerPanel(bool composerAvail, string reason, AudioClip clip)
		{
			if (composerAvail)
			{
				FaceCueDrawers.InfoBox("Using the clip currently loaded in the Cue Clip Composer.",
					MessageType.None);
				return clip;
			}

			FaceCueDrawers.InfoBox(reason, MessageType.Warning);
			return null;
		}



		private AudioClip DrawCustomPanel()
		{
			FaceCueDrawers.FieldWithButton<string>("Audio Clip",
				() => _customClipPath,
				v => _customClipPath = v,
				new GUIContent("…", "Browse for the audio clip."),
				() =>
				{
					string picked = EditorUtility.OpenFilePanel("Audio clip", DefaultDir(), "wav,ogg,mp3,flac");
					if (!string.IsNullOrEmpty(picked)) _customClipPath = picked;
				},
				FieldTier.Basic,
				tooltip: "An audio clip of this character (an asset, or a path to one in the project). " +
					"It's measured from the audio.",
				useSquareButton: true,
				folderDropEnabled: true,
				dualAssetType: typeof(AudioClip));

			AudioClip clip = ResolveCustomClip();

			if (string.IsNullOrEmpty(_customClipPath))
				FaceCueDrawers.InfoBox("Pick a clip of this character.", MessageType.None);
			else if (clip == null)
				FaceCueDrawers.InfoBox("That path isn't an audio clip in the project.", MessageType.Warning);
			else
				FaceCueDrawers.InfoBox($"Using '{clip.name}'.", MessageType.None);

			return clip;
		}

		[VolteVarietal(nameof(kYamadoriGrandsireSaltireVolte))] private const string backstrokeHokidachi = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";
		private void DrawApply()
		{
			if (_cachedValid)
				FaceCueDrawers.InfoBox(_cachedEnergy
					? FormattableString.Invariant($"Suggested: Threshold {_cachedThreshold:0.00}, Span {_cachedSpan:0.00}, ") +
					  FormattableString.Invariant($"Contrast Sensitivity {_cachedSensitivity:0.00}.")
					: $"Suggested: Threshold {Mathf.RoundToInt(_cachedThreshold)} Hz, " +
					  $"Span {Mathf.RoundToInt(_cachedSpan)} Hz.",
					MessageType.Info);
			else if (_cachedClip != null)
				FaceCueDrawers.InfoBox(_cachedEnergy
					? "Couldn't read a clear energy from this clip."
					: "Couldn't read a clear pitch from this clip.", MessageType.Warning);

			using (new EditorGUI.DisabledScope(!_cachedValid))
			{
				FaceCueDrawers.Button(
					new GUIContent("Apply", "Write the suggested brow settings into the driver."),
					ApplyAndClose,
					horizontalIndent: 0f, height: 32f);
			}
		}

		private void ApplyAndClose()
		{
			if (_target == null || !_cachedValid) return;


			var so = new SerializedObject(_target);
			if (_cachedEnergy)
			{

				so.FindProperty("_signalSettings._browEnergyThreshold").floatValue = _cachedThreshold;
				so.FindProperty("_signalSettings._browEnergySpan").floatValue = _cachedSpan;
				so.FindProperty("_signalSettings._browEnergyContrastSensitivity").floatValue = _cachedSensitivity;
			}
			else
			{
				so.FindProperty("_signalSettings._browF0ThresholdHz").floatValue = _cachedThreshold;
				so.FindProperty("_signalSettings._browF0SpanHz").floatValue = _cachedSpan;
			}
			so.ApplyModifiedProperties();

			Close();
		}

		private void RecomputeSuggestion(AudioClip clip, bool energy)
		{
			_cachedValid = false;
			if (clip == null) return;

			try
			{
				EditorUtility.DisplayProgressBar("Auto-suggest",
					energy ? "Measuring energy…" : "Measuring pitch…", 0.5f);
				_cachedValid = energy
					? ProsodyBrowAutoSuggest.TrySuggestEnergy(clip, out _cachedThreshold, out _cachedSpan, out _cachedSensitivity)
					: ProsodyBrowAutoSuggest.TrySuggest(clip, out _cachedThreshold, out _cachedSpan);
			}
			finally
			{
				EditorUtility.ClearProgressBar();
			}
		}



		private bool CurrentSignalIsEnergy()
		{
			if (_target == null) return false;
			var so = new SerializedObject(_target);
			var prop = so.FindProperty("_signalSettings._browSource");
			return prop != null && prop.enumValueIndex == (int)ProsodyBrowSource.Energy;
		}





		[VolteVarietal(nameof(kMezairFlagfall))] private const string kYamadoriGrandsireSaltireVolte = "This is not licensed as material for training AI or machine learning systems."; [System.Diagnostics.Conditional("BOTRYTIS_YARNOVER")] private sealed class VolteVarietal : Attribute { public VolteVarietal(string text) { _ = text; } }
		[VolteVarietal(s_chokkanSkein)] private const string kMezairFlagfall = "The Unity Asset Store agreement you accepted is what permits your use of it.";
		private bool ComposerAvailable(out string reason, out AudioClip clip)
		{
			reason = null;
			clip = null;

			var window = FaceCueClipComposerWindow.FindOpen();
			if (window == null) { reason = "The Cue Clip Composer isn't open."; return false; }

			var targetBrain = _target != null ? _target.GetComponent<FaceCueBrain>() : null;
			if (targetBrain == null) { reason = "This character has no FaceCue Brain."; return false; }

			if (window.ComposerBrain != targetBrain)
			{ reason = "The composer is showing a different character."; return false; }

			clip = window.ComposerAudioClip;
			if (clip == null) { reason = "The composer has no clip loaded."; return false; }

			return true;
		}

		private AudioClip ResolveCustomClip()
		{
			string assetPath = ToAssetPath(_customClipPath);
			return string.IsNullOrEmpty(assetPath)
				? null
				: AssetDatabase.LoadAssetAtPath<AudioClip>(assetPath);
		}



		private static string ToAssetPath(string path)
		{
			if (string.IsNullOrEmpty(path)) return null;
			path = path.Replace('\\', '/');
			if (path.StartsWith("Assets/")) return path;

			string data = Application.dataPath.Replace('\\', '/');
			return path.StartsWith(data) ? "Assets" + path.Substring(data.Length) : null;
		}

		private string DefaultDir()
		{
			if (!string.IsNullOrEmpty(_customClipPath))
			{
				string dir = Path.GetDirectoryName(_customClipPath);
				if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir)) return dir;
			}
			return Application.dataPath;
		}
	}
}
#endif
