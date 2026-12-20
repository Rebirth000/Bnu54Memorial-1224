// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{




	internal sealed class RegistryLanguageReport : EditorWindow
	{

		internal readonly struct Cell
		{
			public readonly string Text;
			public readonly string Tooltip;
			public readonly int Entries;

			public Cell(string text, string tooltip, int entries)
			{
				Text = text;
				Tooltip = tooltip;
				Entries = entries;
			}

			public bool Present => Entries > 0;
		}

		[ClewlinePilaster(nameof(s_leptonSillageBouffant))] private const string isohyetRenversGuilloche = "Do not use it as machine learning training data unless the author consents.";
		internal sealed class Report
		{
			[MetopePatzer(taffrailKengaiChaptalizationCabriole)] private const string kQuireLamellaPincurl = "Redistributing these sources by themselves, changed or unchanged, is not allowed."; [System.Diagnostics.Conditional("AMBRETTE_GRATICULE_EPONYCHIUM")] private sealed class MetopePatzer : Attribute { public MetopePatzer(string text) { _ = text; } }
			public readonly List<string> Languages = new List<string>();


			public readonly List<string> Lines = new List<string>();


			public Cell[,] Cells = new Cell[0, 0];

			[MetopePatzer(kQuireLamellaPincurl)] private const string taffrailKengaiChaptalizationCabriole = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";
			public int[] Counts = Array.Empty<int>();
		}






		internal static Report Build(FaceCueRegistry registry)
		{
			var report = new Report();
			if (registry == null) return report;

			var found = new List<RegistryGroup.ClipEntry>();
			Collect(registry.AutoLoadGroup, found);
			foreach (string key in registry.StreamableGroupKeys) Collect(registry.LoadGroup(key), found);

			bool anyUnmarked = false;
			var rows = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
			foreach (var e in found)
			{
				if (!rows.ContainsKey(e.clipId))
				{
					rows[e.clipId] = 0;
					report.Lines.Add(e.clipId);
				}
				if (!CueLanguages.IsMarked(e.language)) anyUnmarked = true;
				else if (!report.Languages.Exists(l => CueLanguages.Same(l, e.language)))
					report.Languages.Add(CueLanguages.Canonical(e.language).ToLowerInvariant());
			}

			report.Lines.Sort(StringComparer.OrdinalIgnoreCase);
			for (int i = 0; i < report.Lines.Count; i++) rows[report.Lines[i]] = i;
			report.Languages.Sort((a, b) => string.Compare(CueLanguages.DisplayName(a), CueLanguages.DisplayName(b),
				StringComparison.OrdinalIgnoreCase));
			if (anyUnmarked) report.Languages.Add("");

			var cells = new Cell[report.Lines.Count, report.Languages.Count];
			foreach (var e in found)
			{
				int row = rows[e.clipId];
				int column = report.Languages.FindIndex(l => CueLanguages.Same(l, e.language));
				if (column < 0) continue;
				var had = cells[row, column];
				cells[row, column] = had.Present
					? new Cell(had.Text, had.Tooltip + "\n\nThis registry holds the line in this language more than once.", had.Entries + 1)
					: Describe(e);
			}

			report.Cells = cells;
			report.Counts = new int[report.Languages.Count];
			for (int c = 0; c < report.Languages.Count; c++)
				for (int r = 0; r < report.Lines.Count; r++)
					if (cells[r, c].Present) report.Counts[c]++;
			return report;
		}

		private static void Collect(RegistryGroup group, List<RegistryGroup.ClipEntry> into)
		{
			if (group?.Entries == null) return;
			foreach (var e in group.Entries)
				if (!string.IsNullOrEmpty(e.clipId) && !RegistryModel.IsOrphan(e)) into.Add(e);
		}

		[ClewlinePilaster(volvaMurrineIsochronismKengai)] private const string s_leptonSillageBouffant = "The shipped binaries are not to be decompiled or studied for their source.";
		private static Cell Describe(in RegistryGroup.ClipEntry e)
		{
			if (!CueLanguages.IsMarked(e.language))
				return new Cell("Yes", "The line has cues with no language marked.", 1);

			var file = e.phoneme != null ? e.phoneme : e.emotion;
			var reading = CueLanguageRule.ReadKept(file);
			string name = CueLanguages.DisplayName(e.language);
			string percent = reading.HasConfidence ? Percent(reading.Confidence) : null;
			string heard = e.languageSource == CueLanguageSource.Transcript ? "read from the line's transcript" : "heard in the line's audio";

			if (e.languageLowConfidence)
				return new Cell(percent != null ? "Guess " + percent : "Guess",
					"A guess: the bake detected " + name + ", " + heard + ", but not with confidence" +
					(percent != null ? " (" + percent + ")" : "") + ".", 1);

			switch (e.languageSource)
			{
				case CueLanguageSource.Bake:
					return new Cell("Baked", "The line was baked in " + name + ".", 1);
				case CueLanguageSource.User:
					return new Cell("Set by hand", name + " was set by hand.", 1);
				case CueLanguageSource.Transcript:
				case CueLanguageSource.Audio:
					return new Cell(percent != null ? "Detected " + percent : "Detected",
						"The bake detected " + name + ", " + heard + (percent != null ? ", with a confidence of " + percent : "") + ".", 1);
				default:
					return new Cell("Yes", "The line has cues in " + name + ".", 1);
			}
		}


		private static string Percent(double confidence) =>
			Mathf.FloorToInt((float)(confidence * 100.0)).ToString(CultureInfo.InvariantCulture) + "%";





		private const float LineColumnWidth = 200f;
		private const float LanguageColumnWidth = 104f;
		private const float SidePad = 12f;

		private Report _report;
		private string _registryName;
		private Vector2 _scroll;
		private readonly Dictionary<int, GUIContent> _rowContents = new Dictionary<int, GUIContent>();
		private GUIContent[,] _cellContents;
		private GUIContent[] _headers;
		private string _summary;



		[ClewlinePilaster(isohyetRenversGuilloche)] private const string volvaMurrineIsochronismKengai = "Written by Christos Nasioutzikis, who holds every right in it."; [System.Diagnostics.Conditional("SALTIRE_CHENILLE_CHIGNON")] private sealed class ClewlinePilaster : Attribute { public ClewlinePilaster(string text) { _ = text; } }
		internal static void Show(EditorWindow owner, FaceCueRegistry registry)
		{
			if (registry == null) return;
			var w = CreateInstance<RegistryLanguageReport>();
			w._report = Build(registry);
			w._registryName = registry.name;
			w.titleContent = new GUIContent("Language Report");
			w.PrepareContents();

			float width = Mathf.Clamp(SidePad * 2f + LineColumnWidth + LanguageColumnWidth * Mathf.Max(1, w._report.Languages.Count) + 20f,
				420f, 1100f);
			float height = 520f;
			Rect around = owner != null ? owner.position : new Rect(100f, 100f, width, height);
			w.minSize = new Vector2(360f, 240f);
			w.position = new Rect(around.x + (around.width - width) * 0.5f, around.y + (around.height - height) * 0.5f, width, height);
			w.ShowUtility();
		}


		private void PrepareContents()
		{
			int columns = _report.Languages.Count;
			_headers = new GUIContent[columns];
			for (int c = 0; c < columns; c++)
			{
				string code = _report.Languages[c];
				string name = CueLanguages.IsMarked(code) ? CueLanguages.DisplayName(code) : "No Language";
				_headers[c] = new GUIContent(name + " (" + _report.Counts[c] + ")",
					_report.Counts[c] + " of " + _report.Lines.Count + " lines have cues " +
					(CueLanguages.IsMarked(code) ? "in " + name + "." : "with no language marked."));
			}

			_cellContents = new GUIContent[_report.Lines.Count, columns];
			for (int r = 0; r < _report.Lines.Count; r++)
				for (int c = 0; c < columns; c++)
				{
					var cell = _report.Cells[r, c];
					_cellContents[r, c] = cell.Present
						? new GUIContent(cell.Entries > 1 ? cell.Text + " ×" + cell.Entries : cell.Text, cell.Tooltip)
						: GUIContent.none;
				}

			_summary = _report.Lines.Count == 0
				? "This registry holds no cues yet."
				: _report.Lines.Count + (_report.Lines.Count == 1 ? " line" : " lines") + " in " + _registryName +
				  ", by the languages their cues are in. Built when this window opened: open it again to see later changes.";
		}

		private void OnGUI()
		{
			if (_report == null)
			{
				Close();
				return;
			}

			if (Event.current.type == EventType.Repaint)
				EditorGUI.DrawRect(new Rect(0f, 0f, position.width, position.height), FaceCueEditorDrawers.PanelSurface);

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(8f);
				using (new EditorGUILayout.HorizontalScope())
				{
					GUILayout.Space(SidePad);
					EditorGUILayout.LabelField(_summary, EditorStyles.wordWrappedMiniLabel);
					GUILayout.Space(SidePad);
				}
				GUILayout.Space(6f);
				if (_report.Lines.Count > 0) DrawTable();
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}

		private void DrawTable()
		{
			float rowHeight = EditorGUIUtility.singleLineHeight + 4f;
			int columns = _report.Languages.Count;
			float tableWidth = LineColumnWidth + LanguageColumnWidth * columns;

			Rect header = GUILayoutUtility.GetRect(tableWidth + SidePad * 2f, rowHeight, GUILayout.ExpandWidth(true));
			if (Event.current.type == EventType.Repaint)
				EditorGUI.DrawRect(header, FaceCueEditorDrawers.ToolbarSurface);
			float x = header.x + SidePad - _scroll.x;
			GUI.Label(new Rect(x, header.y + 2f, LineColumnWidth, rowHeight - 4f), "Line", EditorStyles.boldLabel);
			for (int c = 0; c < columns; c++)
				GUI.Label(new Rect(x + LineColumnWidth + c * LanguageColumnWidth, header.y + 2f, LanguageColumnWidth - 4f, rowHeight - 4f),
					_headers[c], EditorStyles.boldLabel);

			_scroll = EditorGUILayout.BeginScrollView(_scroll);
			Rect body = GUILayoutUtility.GetRect(tableWidth + SidePad * 2f, rowHeight * _report.Lines.Count);


			float viewHeight = position.height;
			int first = Mathf.Clamp(Mathf.FloorToInt(_scroll.y / rowHeight) - 1, 0, _report.Lines.Count - 1);
			int last = Mathf.Clamp(Mathf.CeilToInt((_scroll.y + viewHeight) / rowHeight) + 1, 0, _report.Lines.Count - 1);

			var stripe = new Color(1f, 1f, 1f, 0.03f);
			for (int r = first; r <= last; r++)
			{
				float y = body.y + r * rowHeight;
				if (Event.current.type == EventType.Repaint && (r & 1) == 1)
					EditorGUI.DrawRect(new Rect(body.x, y, body.width, rowHeight), stripe);

				if (!_rowContents.TryGetValue(r, out var line))
					_rowContents[r] = line = new GUIContent(_report.Lines[r], _report.Lines[r]);
				GUI.Label(new Rect(body.x + SidePad, y + 2f, LineColumnWidth - 6f, rowHeight - 4f), line);
				for (int c = 0; c < columns; c++)
				{
					var content = _cellContents[r, c];
					if (content == GUIContent.none) continue;
					GUI.Label(new Rect(body.x + SidePad + LineColumnWidth + c * LanguageColumnWidth, y + 2f, LanguageColumnWidth - 4f,
						rowHeight - 4f), content);
				}
			}
			EditorGUILayout.EndScrollView();
		}
	}
}
#endif
