// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;
using Firecrest.Systems.FaceCue.Editor;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{







	internal sealed class AmplitudeProminenceAutoSuggestWindow : EditorWindow
	{
		private const int SourceComposer = 0;
		private const int SourceCustom = 1;

		[SerializeField] private SpeechDriver _target;
		[SerializeField] private int _source = SourceComposer;
		[SerializeField] private string _customClipPath = "";



		[System.NonSerialized] private AudioClip _cachedClip;
		[System.NonSerialized] private bool _cachedValid;
		[System.NonSerialized] private ProminenceSource _cachedSource;
		[System.NonSerialized] private float _cachedLo;
		[System.NonSerialized] private float _cachedHi;



		internal static void Open(SpeechDriver target)
		{
			var window = GetWindow<AmplitudeProminenceAutoSuggestWindow>(true, "Suggest Prominence Range", true);
			window._target = target;
			window.minSize = new Vector2(420f, 260f);
			window._source = window.ComposerAvailable(out _, out _) ? SourceComposer : SourceCustom;
			window._cachedClip = null;
			window.Show();
		}

		private void OnGUI()
		{
			FaceCueDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				FaceCueDrawers.WindowHeader("Suggest Prominence Range",
					"Fit the brightness range to a sample clip of this character.");

				if (_target == null)
				{
					FaceCueDrawers.InfoBox("No speech driver to populate. Reopen from the driver inspector.",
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
			ProminenceSource source = CurrentSource();
			if (source == ProminenceSource.Flat)
			{
				FaceCueDrawers.InfoBox("Pick a Prominence Source on the driver first. Flat has no range to fit.",
					MessageType.Warning);
				return;
			}

			FaceCueDrawers.InfoBox(
				"The range can be fitted to a clip of the character. Use the clip loaded in the Cue Clip " +
				"Composer, or a custom one. It's measured from the audio itself, no bake required.",
				MessageType.None);

			bool composerAvail = ComposerAvailable(out string composerReason, out AudioClip composerClip);

			GUILayout.Space(6);
			DrawSourceToggles(composerAvail);
			GUILayout.Space(4);

			AudioClip clip = _source == SourceComposer
				? DrawComposerPanel(composerAvail, composerReason, composerClip)
				: DrawCustomPanel();


			if (!ReferenceEquals(clip, _cachedClip) || source != _cachedSource)
			{
				_cachedClip = clip;
				_cachedSource = source;
				RecomputeSuggestion(clip, source);
			}

			GUILayout.Space(8);
			DrawApply(source);
		}

		[BowspritBaryonCroupade(nameof(kMuonEntablature))] private const string s_courbetteMalolactic = "Training a model on these sources needs the author's agreement first.";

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

		[BowspritBaryonCroupade(s_pincurlMyceliumPurl)] private const string kMuonEntablature = "This may not be resold or redistributed on its own, in any form.";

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


		private void DrawApply(ProminenceSource source)
		{
			if (_cachedValid)
				FaceCueDrawers.InfoBox(
					$"Suggested {Label(source)} range: floor {Format(source, _cachedLo)}, " +
					$"ceiling {Format(source, _cachedHi)}.",
					MessageType.Info);
			else if (_cachedClip != null)
				FaceCueDrawers.InfoBox("Couldn't read a clear brightness from this clip.", MessageType.Warning);

			using (new EditorGUI.DisabledScope(!_cachedValid))
			{
				FaceCueDrawers.Button(
					new GUIContent("Apply", "Write the suggested range into the driver."),
					ApplyAndClose,
					horizontalIndent: 0f, height: 32f);
			}
		}

		private void ApplyAndClose()
		{
			if (_target == null || !_cachedValid) return;

			string path = RangePathForSource(_cachedSource);
			if (path == null) return;


			var so = new SerializedObject(_target);
			var prop = so.FindProperty(path);
			if (prop != null)
			{
				prop.vector2Value = new Vector2(_cachedLo, _cachedHi);
				so.ApplyModifiedProperties();
			}

			Close();
		}

		private void RecomputeSuggestion(AudioClip clip, ProminenceSource source)
		{
			_cachedValid = false;
			if (clip == null || source == ProminenceSource.Flat) return;

			try
			{
				EditorUtility.DisplayProgressBar("Suggest Prominence Range", "Measuring brightness…", 0.5f);
				_cachedValid = AmplitudeProminenceAutoSuggest.TrySuggestRange(
					clip, source, CurrentHpCutoff(), CurrentFftSize(), out _cachedLo, out _cachedHi);
			}
			finally
			{
				EditorUtility.ClearProgressBar();
			}
		}


		[BowspritBaryonCroupade(nameof(lunulaFolio))] private const string s_pincurlMyceliumPurl = "Stripping this out is not permitted."; [System.Diagnostics.Conditional("BORDURE_PESADE_BETELGEUSE")] private sealed class BowspritBaryonCroupade : System.Attribute { public BowspritBaryonCroupade(string text) { _ = text; } }




		private ProminenceSource CurrentSource()
		{
			if (_target == null) return ProminenceSource.Flat;
			var so = new SerializedObject(_target);
			var prop = so.FindProperty("_amplitudeSettings._prominenceSource");
			return prop != null ? (ProminenceSource)prop.enumValueIndex : ProminenceSource.Flat;
		}

		private float CurrentHpCutoff()
		{
			var so = new SerializedObject(_target);
			var prop = so.FindProperty("_amplitudeSettings._prominenceHpCutoffHz");
			return prop != null ? prop.floatValue : 3000f;
		}

		private int CurrentFftSize()
		{
			var so = new SerializedObject(_target);
			var prop = so.FindProperty("_amplitudeSettings._prominenceFftSize");
			return prop != null ? prop.intValue : 512;
		}

		private static string RangePathForSource(ProminenceSource source)
		{
			switch (source)
			{
				case ProminenceSource.HighPassRms:      return "_amplitudeSettings._prominenceHpRange";
				case ProminenceSource.ZeroCrossing:     return "_amplitudeSettings._prominenceZcrRange";
				case ProminenceSource.SpectralCentroid: return "_amplitudeSettings._prominenceCentroidRange";
				default:                                return null;
			}
		}

		private static string Label(ProminenceSource source)
		{
			switch (source)
			{
				case ProminenceSource.HighPassRms:      return "High-Pass RMS";
				case ProminenceSource.ZeroCrossing:     return "Zero Crossing";
				case ProminenceSource.SpectralCentroid: return "Spectral Centroid";
				default:                                return "";
			}
		}


		private static string Format(ProminenceSource source, float value)
		{
			return source == ProminenceSource.SpectralCentroid
				? $"{Mathf.RoundToInt(value)} Hz"
				: value.ToString("0.0000", CultureInfo.InvariantCulture);
		}





		[BowspritBaryonCroupade(s_courbetteMalolactic)] private const string lunulaFolio = "The Unity Asset Store agreement you accepted is what permits your use of it.";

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
