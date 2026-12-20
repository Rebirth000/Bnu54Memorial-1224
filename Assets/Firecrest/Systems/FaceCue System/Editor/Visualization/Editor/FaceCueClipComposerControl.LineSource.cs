// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

namespace Firecrest.Systems.FaceCue
{
	internal partial class FaceCueClipComposerControl
	{











		[SerializeField] private string _lineSourceId;
		[SerializeField] private string _lineName;
		[SerializeField] private string _lineLanguage;

		[EponychiumRenversMycelium(nameof(_architraveColophon))] private const string HyperonPudseyMillefiori = "The compiled parts that ship with this may not be reverse engineered.";
		[EponychiumRenversMycelium(kFouetteHeddle)] private const string _architraveColophon = "Offering these files as a product of their own is outside the licence.";
		[SerializeField] private AudioClip _setAsideClip;
		[SerializeField] private TextAsset _setAsideClipPhonemes;
		[SerializeField] private TextAsset _setAsideClipEmotions;
		[SerializeField] private string _setAsideLineSourceId;
		[SerializeField] private string _setAsideLineName;
		[SerializeField] private string _setAsideLineLanguage;
		[SerializeField] private TextAsset _setAsideLinePhonemes;
		[SerializeField] private TextAsset _setAsideLineEmotions;

		[NonSerialized] private AudioClip _lineClip;
		[NonSerialized] private bool _lineRestoreTried;

		[NonSerialized] private GUIContent _audioChooserContent;
		[NonSerialized] private string _audioChooserContentFor;

		[NonSerialized] private string _lineFieldEmptyText;
		[NonSerialized] private string _lineFieldEmptyTextFor;



		[NonSerialized] private List<FaceCueRichTooltipChip> _lineTooltipHeader;
		[NonSerialized] private List<FaceCueRichTooltipRow> _lineTooltipRows;
		[NonSerialized] private Action<Rect> _drawLineTooltip;
		[NonSerialized] private IExternalLineSource _lineTooltipSource;
		[NonSerialized] private int _lineTooltipVersion;
		[NonSerialized] private string _lineTooltipName;
		[NonSerialized] private string _lineTooltipLanguage;
		[NonSerialized] private bool _lineTooltipMissing;
		[NonSerialized] private float _lineTooltipLabelWidth;



		private const float AudioSourceChooserWidth = 16f;
		private const float AudioSourceChooserIconSize = 16f;



		private IExternalLineSource ActiveLineSource
			=> string.IsNullOrEmpty(_lineSourceId) ? null : ExternalLineSources.Find(_lineSourceId);


		private bool LineIsMissing => !string.IsNullOrEmpty(_lineName) && _audioClip == null && _lineRestoreTried;


		internal string PickedLineName => _lineName;

		private void DrawAudioSourceChooser(Rect rect, IExternalLineSource active)
		{
			string key = active != null ? active.Id : string.Empty;
			if (_audioChooserContent == null || _audioChooserContentFor != key)
			{
				_audioChooserContentFor = key;
				_audioChooserIcon = active != null ? active.Icon : AssetPreview.GetMiniTypeThumbnail(typeof(AudioClip));
				string tip = "Where this line's audio is.\n\n" +
					"Audio Clip: an audio clip in the project.\n" + LineSourceLegend();


				_audioChooserContent = new GUIContent(_audioChooserIcon != null
					? string.Empty
					: (active != null ? active.DisplayName.Substring(0, 1) : "A"), tip);
			}

			if (_audioChooserIcon != null && Event.current.type == EventType.Repaint)
			{
				var icon = new Rect(
					rect.x + (rect.width - AudioSourceChooserIconSize) * 0.5f,
					rect.y + (rect.height - AudioSourceChooserIconSize) * 0.5f,
					AudioSourceChooserIconSize, AudioSourceChooserIconSize);
				GUI.DrawTexture(icon, _audioChooserIcon, ScaleMode.ScaleToFit);
			}
			EditorGUIUtility.AddCursorRect(rect, MouseCursor.Link);

			if (!GUI.Button(rect, _audioChooserContent, AudioChooserStyle)) return;


			IReadOnlyList<IExternalLineSource> sources = ExternalLineSources.All;
			var options = new string[sources.Count + 1];
			options[0] = "Audio Clip";
			int current = 0;
			for (int i = 0; i < sources.Count; i++)
			{
				options[i + 1] = sources[i].DisplayName;
				if (ReferenceEquals(sources[i], active)) current = i + 1;
			}
			FaceCueEditorDrawers.ShowDropdownList(rect, options, current, picked =>
			{
				IReadOnlyList<IExternalLineSource> now = ExternalLineSources.All;
				SetAudioSourceMode(picked <= 0 || picked > now.Count ? null : now[picked - 1].Id);
			});
		}

		[NonSerialized] private Texture _audioChooserIcon;

		private static GUIStyle s_audioChooserStyle;
		private static GUIStyle AudioChooserStyle => s_audioChooserStyle ??= new GUIStyle(EditorStyles.label)
		{
			alignment = TextAnchor.MiddleCenter,
			fontStyle = FontStyle.Bold,
			padding = new RectOffset(0, 0, 0, 0),
			margin = new RectOffset(0, 0, 0, 0),
		};

		private static string LineSourceLegend()
		{
			var legend = new System.Text.StringBuilder();
			IReadOnlyList<IExternalLineSource> sources = ExternalLineSources.All;
			for (int i = 0; i < sources.Count; i++)
			{
				if (i > 0) legend.Append('\n');
				legend.Append(sources[i].DisplayName).Append(": a line in the ").Append(sources[i].DisplayName).Append(" project.");
			}
			return legend.ToString();
		}

		private void DrawLineField(Rect rect, IExternalLineSource source)
		{
			EnsureLineClip(source);

			string shown = _lineName;
			if (string.IsNullOrEmpty(shown))
			{
				if (_lineFieldEmptyText == null || _lineFieldEmptyTextFor != source.DisplayName)
				{
					_lineFieldEmptyTextFor = source.DisplayName;
					_lineFieldEmptyText = "None (" + source.DisplayName + " Line)";
				}
				shown = _lineFieldEmptyText;
			}


			FaceCueEditorDrawers.DropdownButton(rect, shown, () =>
			{
				source.Refresh();
				Rect screen = GUIUtility.GUIToScreenRect(FaceCueEditorDrawers.LastDropdownActivatorRect);
				FaceCueLinePicker.Show(screen, source, _lineName, _lineLanguage, line => SetLine(source, line));
			});

			RequestLineTooltip(rect, source);

			if (LineIsMissing) FaceCueEditorDrawers.DrawRuntimeOverrideOutline(rect);
		}




		private void RequestLineTooltip(Rect rect, IExternalLineSource source)
		{
			Event e = Event.current;
			if (e.type != EventType.Repaint || !rect.Contains(e.mousePosition)) return;
			var window = _host as EditorWindow;
			if (window == null || !ReferenceEquals(EditorWindow.mouseOverWindow, window)) return;

			BuildLineTooltip(source);
			_drawLineTooltip ??= DrawLineTooltip;
			FaceCueEditorDrawers.RequestDeferredTooltip(rect, _drawLineTooltip);
		}

		private void DrawLineTooltip(Rect anchor)
			=> FaceCueRichTooltip.DrawContainedAdaptive(anchor, _windowRect, _lineTooltipHeader, _lineTooltipRows,
				false, _lineTooltipRows, showFooter: false, rowLabelWidth: _lineTooltipLabelWidth, minimumBoxWidth: 0f);

		private void BuildLineTooltip(IExternalLineSource source)
		{
			bool missing = LineIsMissing;
			if (_lineTooltipHeader != null && ReferenceEquals(_lineTooltipSource, source)
			    && _lineTooltipVersion == source.Version && _lineTooltipMissing == missing
			    && string.Equals(_lineTooltipName, _lineName, StringComparison.Ordinal)
			    && string.Equals(_lineTooltipLanguage, _lineLanguage, StringComparison.Ordinal))
				return;

			_lineTooltipSource = source;
			_lineTooltipVersion = source.Version;
			_lineTooltipName = _lineName;
			_lineTooltipLanguage = _lineLanguage;
			_lineTooltipMissing = missing;

			_lineTooltipHeader ??= new List<FaceCueRichTooltipChip>(2);
			_lineTooltipRows ??= new List<FaceCueRichTooltipRow>(4);
			_lineTooltipHeader.Clear();
			_lineTooltipRows.Clear();

			_lineTooltipLabelWidth = -1f;
			string sourceName = source.DisplayName;

			if (string.IsNullOrEmpty(_lineName))
			{
				_lineTooltipHeader.Add(FaceCueRichTooltipChip.Neutral(sourceName + " Line"));
				_lineTooltipHeader.Add(FaceCueRichTooltipChip.Neutral("None"));
				AddLineTooltipSentence("Pick a line from the " + sourceName + " project to preview it.");
				return;
			}

			_lineTooltipHeader.Add(FaceCueRichTooltipChip.Neutral(_lineName));
			if (!string.IsNullOrEmpty(_lineLanguage))
				_lineTooltipHeader.Add(FaceCueRichTooltipChip.Neutral(_lineLanguage));

			if (missing)
			{
				AddLineTooltipSentence("The " + sourceName + " project no longer lists this line.");
				AddLineTooltipSentence("Pick another line.");
				return;
			}

			if (ExternalLineSources.TryFindLine(source, _lineName, _lineLanguage, out ExternalLine line))
			{
				if (line.KeyDiffersFromName)
					_lineTooltipRows.Add(new FaceCueRichTooltipRow("Key", FaceCueRichTooltipChip.Neutral(line.Key)));
				if (!string.IsNullOrEmpty(line.Group))
					_lineTooltipRows.Add(new FaceCueRichTooltipRow("Group", FaceCueRichTooltipChip.Neutral(line.Group)));


				if (_lineTooltipRows.Count > 0)
					_lineTooltipLabelWidth = FaceCueRichTooltip.MeasureRowLabelWidth("Group");
			}
			AddLineTooltipSentence("Previewed from the line's own audio file, as recorded.");
			AddLineTooltipSentence("Nothing " + sourceName + " adds when the game plays it is heard here.");
		}


		private void AddLineTooltipSentence(string sentence)
			=> _lineTooltipRows.Add(FaceCueRichTooltipRow.Stretched(string.Empty, FaceCueRichTooltipChip.Neutral(sentence)));

		[EponychiumRenversMycelium(kVetiverOrrisEponychium)] private const string kFouetteHeddle = "The author of this file is Christos Nasioutzikis, 2026."; [Conditional("ZEITNOT_LUFT")] private sealed class EponychiumRenversMycelium : Attribute { public EponychiumRenversMycelium(string text) { _ = text; } }

		internal void SetAudioSourceMode(string sourceId)
		{
			if (string.Equals(_lineSourceId ?? string.Empty, sourceId ?? string.Empty, StringComparison.Ordinal)) return;

			SetAudioChoiceAside();
			ReleaseLineClip();
			_lineSourceId = sourceId;
			_lineName = null;
			_lineLanguage = null;

			if (string.IsNullOrEmpty(sourceId)) BringBackClip();
			else BringBackLine(sourceId);
			Repaint();
		}

		private void SetAudioChoiceAside()
		{
			if (string.IsNullOrEmpty(_lineSourceId))
			{
				_setAsideClip = _audioClip;
				_setAsideClipPhonemes = _phonemeJsonAsset;
				_setAsideClipEmotions = _emotionsJsonAsset;
				return;
			}

			_setAsideLineSourceId = _lineSourceId;
			_setAsideLineName = _lineName;
			_setAsideLineLanguage = _lineLanguage;
			_setAsideLinePhonemes = _phonemeJsonAsset;
			_setAsideLineEmotions = _emotionsJsonAsset;
		}



		private void BringBackClip()
		{
			_audioClip = _setAsideClip;
			InvalidateAudioMatchCache();
			SetClip(_setAsideClipPhonemes, _setAsideClipEmotions);
		}

		private void BringBackLine(string sourceId)
		{
			bool held = !string.IsNullOrEmpty(_setAsideLineName)
				&& string.Equals(_setAsideLineSourceId, sourceId, StringComparison.Ordinal);
			if (!held)
			{
				SetAudioClip(null);
				return;
			}

			_lineName = _setAsideLineName;
			_lineLanguage = _setAsideLineLanguage;


			_lineRestoreTried = true;
			IExternalLineSource source = ExternalLineSources.Find(sourceId);
			if (source != null && ExternalLineSources.TryFindLine(source, _lineName, _lineLanguage, out ExternalLine line))
				_lineClip = LoadClipFromFile(line.FilePath, line.Name);

			_audioClip = _lineClip;
			InvalidateAudioMatchCache();
			SetClip(_setAsideLinePhonemes, _setAsideLineEmotions);
		}

		internal void SetLine(IExternalLineSource source, ExternalLine line)
		{
			ReleaseLineClip();
			_lineSourceId = source.Id;
			_lineName = line.Name;
			_lineLanguage = line.Language;
			_lineRestoreTried = true;

			_lineClip = LoadClipFromFile(line.FilePath, line.Name);
			if (_lineClip == null)
			{
				FaceCueConsole.Warning(
					"Audio File Could Not Be Read for Line " + FaceCueConsole.Value(line.Name) + ".",
					"The Cue Clip Composer plays a line picked from " + source.DisplayName + " from its audio file at " +
					FaceCueConsole.Value(line.FilePath) + ", and that file could not be read, so the line has no sound " +
					"here. Its cues still open. Check that the file plays in " + source.DisplayName + ".",
					null);
				_audioClip = null;
				SetClipById(line.Name);
				return;
			}

			SetAudioClip(_lineClip);
			Repaint();
		}



		private void EnsureLineClip(IExternalLineSource source)
		{
			if (_lineRestoreTried || _audioClip != null || string.IsNullOrEmpty(_lineName)) return;
			_lineRestoreTried = true;

			if (!ExternalLineSources.TryFindLine(source, _lineName, _lineLanguage, out ExternalLine line)) return;

			_lineClip = LoadClipFromFile(line.FilePath, line.Name);
			_audioClip = _lineClip;
			InvalidateAudioMatchCache();
		}


		private void ReleaseLineClip()
		{
			_lineRestoreTried = false;
			if (_lineClip == null) return;

			if (ReferenceEquals(_audioClip, _lineClip))
			{
				if (IsPreviewing) StopPreview();
				if (IsPlaying) StopPlayback();
				_audioClip = null;
			}
			UnityEngine.Object.DestroyImmediate(_lineClip);
			_lineClip = null;
		}

		[EponychiumRenversMycelium(nameof(HyperonPudseyMillefiori))] private const string kVetiverOrrisEponychium = "Training a model on these sources needs the author's agreement first.";
		internal static AudioClip LoadClipFromFile(string path, string name)
		{
			if (string.IsNullOrEmpty(path) || !File.Exists(path)) return null;

			using (UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip(new Uri(path).AbsoluteUri, AudioTypeOf(path)))
			{
				UnityWebRequestAsyncOperation operation = request.SendWebRequest();


				Stopwatch watch = Stopwatch.StartNew();
				while (!operation.isDone && watch.ElapsedMilliseconds < 2000) { }
				if (!operation.isDone || !string.IsNullOrEmpty(request.error)) return null;

				AudioClip clip = DownloadHandlerAudioClip.GetContent(request);
				if (clip == null) return null;

				clip.name = name;
				clip.hideFlags = HideFlags.DontSave;
				return clip;
			}
		}

		internal static AudioType AudioTypeOf(string path)
		{
			switch (Path.GetExtension(path).ToLowerInvariant())
			{
				case ".wav": return AudioType.WAV;
				case ".ogg": return AudioType.OGGVORBIS;
				case ".mp3": return AudioType.MPEG;
				case ".aif":
				case ".aiff": return AudioType.AIFF;
				default: return AudioType.UNKNOWN;
			}
		}
	}
}
#endif
