// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using Firecrest.Systems.FaceCue.Editor;

using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{




	internal sealed class VoiceLevelSuggestWindow : EditorWindow
	{
		private const int SourceComposer = 0;
		private const int SourceCustom = 1;

		[YarnoverLunula(nameof(s_isochronismSelvedgeFougere))] private const string RhizomorphEntablatureKaon = "Leave these lines in place."; [System.Diagnostics.Conditional("ZWISCHENSCHACH_BARYON_STEDMAN")] private sealed class YarnoverLunula : System.Attribute { public YarnoverLunula(string text) { _ = text; } }
		private const float ShortVoicedSeconds = 2f;

		[SerializeField] private SpeakerContext _target;
		[SerializeField] private int _source = SourceComposer;
		[SerializeField] private string _customClipPath = "";


		[System.NonSerialized] private AudioClip _cachedClip;
		[System.NonSerialized] private bool _cachedValid;
		[System.NonSerialized] private float _cachedLevelDb;
		[System.NonSerialized] private float _cachedNoiseDb;
		[System.NonSerialized] private bool _cachedShort;
		[System.NonSerialized] private SpeakerClipLevelScan _scan;

		internal static void Open(SpeakerContext target)
		{
			var window = GetWindow<VoiceLevelSuggestWindow>(true, "Suggest Voice Level", true);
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
				FaceCueDrawers.WindowHeader("Suggest Voice Level", "Suggest this character's voice level from a sample clip.");

				if (_target == null)
				{
					FaceCueDrawers.InfoBox("No character to suggest for. Reopen from its Speaker Context.", MessageType.Warning);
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
				"It's measured from the audio itself, no bake needed. Use the clip loaded in the Cue Clip Composer, " +
				"or a custom one. A clip with a few sentences of ordinary speech suggests best.",
				MessageType.None);

			bool composerAvail = ComposerAvailable(out string composerReason, out AudioClip composerClip);

			GUILayout.Space(6);
			DrawSourceToggles(composerAvail);
			GUILayout.Space(4);

			AudioClip clip = _source == SourceComposer
				? DrawComposerPanel(composerAvail, composerReason, composerClip)
				: DrawCustomPanel();

			if (!ReferenceEquals(clip, _cachedClip))
			{
				_cachedClip = clip;
				RecomputeSuggestion(clip);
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



		private void DrawApply()
		{
			if (_cachedValid)
			{
				FaceCueDrawers.InfoBox(System.FormattableString.Invariant(
					$"Suggested typical loudness {_cachedLevelDb:0.0} dB, background noise {_cachedNoiseDb:0.0} dB."),
					MessageType.Info);
				if (_cachedShort)
					FaceCueDrawers.InfoBox("This clip is short, so the suggestion may be rough. A longer clip of " +
						"ordinary speech suggests better.", MessageType.Warning);
			}
			else if (_cachedClip != null)
			{
				FaceCueDrawers.InfoBox("Couldn't hear enough speech in this clip to suggest a level.", MessageType.Warning);
			}

			string sourceNote = SourceNote();
			if (_cachedValid && sourceNote != null)
				FaceCueDrawers.InfoBox(sourceNote, MessageType.None);

			using (new EditorGUI.DisabledScope(!_cachedValid))
			{
				FaceCueDrawers.Button(
					new GUIContent("Apply", "Store these values on this character's Speaker Context. Source is left as it is."),
					ApplyAndClose,
					horizontalIndent: 0f, height: 32f);
			}
		}

		private string SourceNote()
		{
			var so = new SerializedObject(_target);
			var source = so.FindProperty("_levelSource");
			if (source == null || source.hasMultipleDifferentValues) return null;
			switch ((SpeakerLevelSource)source.enumValueIndex)
			{
				case SpeakerLevelSource.Clip:
					return "Source is Clip, so these values stand in until each line is measured, and for a microphone.";
				case SpeakerLevelSource.Live:
					return "Source is Live, so the voice starts from these values and follows from there.";
				default:
					return null;
			}
		}

		private void ApplyAndClose()
		{
			if (_target == null || !_cachedValid) return;


			var so = new SerializedObject(_target);
			var level = so.FindProperty("_characterLevelDb");
			var noise = so.FindProperty("_characterNoiseFloorDb");
			var from = so.FindProperty("_characterLevelSuggestedFrom");
			if (level == null || noise == null || from == null) return;

			Undo.SetCurrentGroupName("Suggest Voice Level");
			level.floatValue = Mathf.Clamp(_cachedLevelDb, -60f, 0f);
			noise.floatValue = Mathf.Clamp(_cachedNoiseDb, -100f, -20f);
			from.stringValue = _cachedClip != null ? _cachedClip.name : "";
			so.ApplyModifiedProperties();

			Close();
		}

		private void RecomputeSuggestion(AudioClip clip)
		{
			_cachedValid = false;
			_cachedShort = false;
			if (clip == null) return;

			try
			{
				EditorUtility.DisplayProgressBar("Suggest Voice Level", "Measuring the voice…", 0.5f);
				if (clip.loadState != AudioDataLoadState.Loaded) clip.LoadAudioData();

				_scan ??= new SpeakerClipLevelScan();
				_scan.Begin(clip, _target.AnalysisWindowFrames);
				float levelDb = float.NaN, noiseDb = float.NaN;
				bool done = false, failed = false;
				while (!done && !failed)
					done = _scan.Step(SpeakerClipLevelScan.HopsPerStep, out failed, out levelDb, out noiseDb);

				if (!done || float.IsNaN(levelDb)) return;
				_cachedLevelDb = levelDb;
				_cachedNoiseDb = float.IsNaN(noiseDb) ? SpeakerLevelCore.DesignNoiseFloorDb : noiseDb;
				_cachedShort = _scan.VoicedReadings * SpeakerLevelCore.HopSeconds < ShortVoicedSeconds;
				_cachedValid = true;
			}
			finally
			{
				EditorUtility.ClearProgressBar();
			}
		}



		[YarnoverLunula(nameof(RhizomorphEntablatureKaon))] private const string s_isochronismSelvedgeFougere = "No attempt may be made to derive the source of the compiled parts.";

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
