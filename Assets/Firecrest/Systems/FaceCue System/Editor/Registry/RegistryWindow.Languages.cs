// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{



	internal sealed partial class RegistryWindow
	{

		private const int LanguageBucketSize = 15;

		private static List<string> s_allLanguages;

		private void OnLanguagesChanged(FaceCueRegistry registry)
		{
			if (registry != _registry) return;
			InvalidateRowFindings();
			InvalidateVisibleRows();
			Repaint();
		}

		[GulesBetelgeuse(ShohinKilimBowsprit)] private const string _foliotPileus = "Removing or changing this text is not allowed.";




		private List<CueLanguageEdits.Target> TargetsForRow(GroupSlot slot, in RegistryGroup.ClipEntry entry)
		{
			if (_selected.Count > 1 && _selected.Contains(SelectionKey(slot.key, entry))) return SelectedTargets();
			return new List<CueLanguageEdits.Target> { new CueLanguageEdits.Target(slot.group, entry) };
		}

		private List<CueLanguageEdits.Target> SelectedTargets()
		{
			var targets = new List<CueLanguageEdits.Target>(_selected.Count);
			foreach (var key in _selected)
				if (ResolveSelection(key, out var group, out var clipId, out var language)
				    && group.TryGet(clipId, language, out var entry))
					targets.Add(new CueLanguageEdits.Target(group, entry));
			return targets;
		}

		private static bool AnyGuess(List<CueLanguageEdits.Target> targets)
		{
			foreach (var t in targets)
				if (t.Entry.languageLowConfidence && CueLanguages.IsMarked(t.Entry.language)) return true;
			return false;
		}







		private List<RigSetupTextDropdown.Item> LanguageItems(List<CueLanguageEdits.Target> targets)
		{
			var items = new List<RigSetupTextDropdown.Item>();
			bool single = targets.Count == 1;
			RegistryGroup.ClipEntry only = single ? targets[0].Entry : default;

			if (single && CueLanguageEdits.LanguageIsTheBakes(only))
			{
				items.Add(RigSetupTextDropdown.Item.DisabledHint(
					CueLanguages.DisplayName(only.language) + " (from the bake, bake again to change)"));
				return items;
			}


			HashSet<string> clipHas = single ? LanguagesOfClip(only.clipId) : null;

			var used = LanguagesInRegistry();
			foreach (string code in used) items.Add(LanguageItem(code, targets, only, clipHas));

			var rest = new List<string>();
			foreach (string code in AllLanguages())
				if (!used.Exists(u => CueLanguages.Same(u, code))) rest.Add(code);

			if (used.Count > 0 && rest.Count > 0) items.Add(RigSetupTextDropdown.Item.SeparatorRow());
			AddLanguageBuckets(items, rest, code => LanguageItem(code, targets, only, clipHas));

			items.Add(RigSetupTextDropdown.Item.SeparatorRow());
			bool unmarked = single && !CueLanguages.IsMarked(only.language);
			items.Add(RigSetupTextDropdown.Item.Pick("No Language", unmarked, () => SetLanguageOn(targets, "")));
			return items;
		}

		private RigSetupTextDropdown.Item LanguageItem(string code, List<CueLanguageEdits.Target> targets,
			RegistryGroup.ClipEntry only, HashSet<string> clipHas)
		{
			string name = CueLanguages.DisplayName(code);
			if (clipHas == null) return RigSetupTextDropdown.Item.Pick(name, false, () => SetLanguageOn(targets, code));

			bool current = CueLanguages.Same(only.language, code);
			if (!current && clipHas.Contains(CueLanguages.Canonical(code)))
				return RigSetupTextDropdown.Item.DisabledHint(name + " (" + only.clipId + " has one)");
			return RigSetupTextDropdown.Item.Pick(name, current, () => SetLanguageOn(targets, code));
		}

		private List<string> LanguagesInRegistry()
		{
			var found = new List<string>();
			foreach (var slot in EnumerateGroups())
			{
				if (slot.group?.Entries == null) continue;
				foreach (var e in slot.group.Entries)
					if (CueLanguages.IsMarked(e.language) && !found.Exists(f => CueLanguages.Same(f, e.language)))
						found.Add(e.language.ToLowerInvariant());
			}
			found.Sort((a, b) => string.Compare(CueLanguages.DisplayName(a), CueLanguages.DisplayName(b),
				StringComparison.OrdinalIgnoreCase));
			return found;
		}

		private HashSet<string> LanguagesOfClip(string clipId)
		{
			var has = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (var slot in EnumerateGroups())
			{
				if (slot.group?.Entries == null) continue;
				foreach (var e in slot.group.Entries)
					if (CueLanguages.IsMarked(e.language) && string.Equals(e.clipId, clipId, StringComparison.OrdinalIgnoreCase))
						has.Add(CueLanguages.Canonical(e.language));
			}
			return has;
		}





		internal static void AddLanguageBuckets(List<RigSetupTextDropdown.Item> items, List<string> codes,
			Func<string, RigSetupTextDropdown.Item> make)
		{
			for (int i = 0; i < codes.Count; i += LanguageBucketSize)
			{
				int end = Mathf.Min(codes.Count, i + LanguageBucketSize);
				var children = new List<RigSetupTextDropdown.Item>(end - i);
				for (int j = i; j < end; j++) children.Add(make(codes[j]));
				items.Add(RigSetupTextDropdown.Item.Submenu(
					CueLanguages.DisplayName(codes[i]) + " to " + CueLanguages.DisplayName(codes[end - 1]), children));
			}
		}


		internal static List<string> AllLanguages()
		{
			if (s_allLanguages != null) return s_allLanguages;
			var entries = new List<LanguageDisplayMap.Entry>();
			foreach (var entry in LanguageDisplayMap.Defaults)
				if (!string.IsNullOrEmpty(entry.Iso6391)) entries.Add(entry);
			entries.Sort((a, b) => string.Compare(a.DisplayName, b.DisplayName, StringComparison.OrdinalIgnoreCase));
			s_allLanguages = new List<string>(entries.Count);
			foreach (var entry in entries)
				if (!s_allLanguages.Exists(c => CueLanguages.Same(c, entry.Iso6391))) s_allLanguages.Add(entry.Iso6391);
			return s_allLanguages;
		}





		private void ShowLanguageMenu(Rect activator, List<CueLanguageEdits.Target> targets)
		{
			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(activator.position), activator.size);
			RigSetupTextDropdown.Show(screen, LanguageItems(targets));
		}

		private void ShowRowContextMenu(GroupSlot slot, RegistryGroup.ClipEntry entry, Vector2 mouse)
		{
			var targets = TargetsForRow(slot, entry);
			bool many = targets.Count > 1;
			var items = new List<RigSetupTextDropdown.Item>
			{
				RigSetupTextDropdown.Item.Submenu(many ? "Language (" + targets.Count + " Selected)" : "Language",
					LanguageItems(targets)),
			};
			string confirm = many ? "Confirm Languages" : "Confirm Language";
			items.Add(AnyGuess(targets)
				? RigSetupTextDropdown.Item.Pick(confirm, false, () => ConfirmLanguageOn(targets))
				: RigSetupTextDropdown.Item.DisabledHint(confirm));

			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(mouse), new Vector2(1f, 1f));
			RigSetupTextDropdown.Show(screen, items);
		}


		private void AddLanguageActionItems(List<RigSetupTextDropdown.Item> items, bool hasSelection)
		{
			if (!hasSelection)
			{
				items.Add(RigSetupTextDropdown.Item.DisabledHint("Set Language"));
				items.Add(RigSetupTextDropdown.Item.DisabledHint("Confirm Languages"));
				return;
			}
			var targets = SelectedTargets();
			items.Add(targets.Count > 0
				? RigSetupTextDropdown.Item.Submenu("Set Language", LanguageItems(targets))
				: RigSetupTextDropdown.Item.DisabledHint("Set Language"));
			items.Add(AnyGuess(targets)
				? RigSetupTextDropdown.Item.Pick("Confirm Languages", false, () => ConfirmLanguageOn(targets))
				: RigSetupTextDropdown.Item.DisabledHint("Confirm Languages"));
		}


		private void AddSelectGroupItems(List<RigSetupTextDropdown.Item> selectChildren)
		{
			bool any = false;
			foreach (var slot in EnumerateGroups())
			{
				if (slot.group == null) continue;
				if (!any)
				{
					selectChildren.Add(RigSetupTextDropdown.Item.SeparatorRow());
					any = true;
				}
				string key = slot.key;
				selectChildren.Add(RigSetupTextDropdown.Item.Pick(GroupDisplayName(slot), false, () => SelectGroup(key)));
			}
		}

		private void SelectGroup(string groupKey)
		{
			_selected.Clear();
			foreach (var (slot, entry) in EnumerateVisibleEntries())
				if (slot.key == groupKey) _selected.Add(SelectionKey(slot.key, entry));
			Repaint();
		}

		private void SelectKeys(List<string> keys)
		{
			_selected.Clear();
			foreach (var key in keys) _selected.Add(key);
			ClearFiltersForAuthoring();
			Repaint();
		}





		private void SetLanguageOn(List<CueLanguageEdits.Target> targets, string language)
		{
			var result = CueLanguageEdits.SetLanguage(_registry, targets, language);
			RekeySelection(targets);
			AfterLanguageEdit();
			if (targets.Count > 1 || result.Skipped > result.Unchanged) ReportLanguageEdit(result, language);
		}

		private void ConfirmLanguageOn(List<CueLanguageEdits.Target> targets)
		{
			CueLanguageEdits.Confirm(targets);
			AfterLanguageEdit();
		}

		private void AfterLanguageEdit()
		{
			InvalidateRowFindings();
			InvalidateVisibleRows();
			Repaint();
		}


		private void RekeySelection(List<CueLanguageEdits.Target> targets)
		{
			foreach (var t in targets)
			{
				string groupKey = GroupKeyForTarget(t.Group);
				string was = SelectionKey(groupKey, t.Entry);
				if (!_selected.Remove(was)) continue;
				_selected.Add(TryFindSameEntry(t.Group, t.Entry, out var now) ? SelectionKey(groupKey, now) : was);
				if (_selectAnchor == was) _selectAnchor = null;
			}
		}


		private static bool TryFindSameEntry(RegistryGroup group, in RegistryGroup.ClipEntry was, out RegistryGroup.ClipEntry now)
		{
			now = default;
			if (group?.Entries == null) return false;
			foreach (var e in group.Entries)
			{
				if (!string.Equals(e.clipId, was.clipId, StringComparison.OrdinalIgnoreCase)) continue;
				if (e.phoneme != was.phoneme || e.emotion != was.emotion) continue;
				now = e;
				return true;
			}
			return false;
		}

		private static void ReportLanguageEdit(CueLanguageEdits.Result result, string language)
		{
			bool marked = CueLanguages.IsMarked(language);
			string name = marked ? CueLanguages.DisplayName(language) : "";
			var body = new System.Text.StringBuilder();

			if (result.Changed > 0)
				body.Append(Lines(result.Changed)).Append(result.Changed == 1 ? " is " : " are ")
					.Append(marked ? "now marked " + name + "." : "now left with no language marked.");
			else
				body.Append("No line changed.");

			if (result.FromTheBake > 0)
				body.Append("\n\n").Append(Lines(result.FromTheBake)).Append(result.FromTheBake == 1 ? " keeps its" : " keep their")
					.Append(" language, because it came from the bake: the cues were made for it, so changing it means baking ")
					.Append(result.FromTheBake == 1 ? "the line" : "the lines").Append(" again")
					.Append(marked ? " in " + name + "." : ".");
			if (result.AlreadyHeld > 0)
				body.Append("\n\n").Append(Lines(result.AlreadyHeld)).Append(result.AlreadyHeld == 1 ? " keeps its" : " keep their")
					.Append(" language, because this registry already holds the same line in ").Append(name)
					.Append(", and it holds one entry for each line in each language.");
			if (result.Unchanged > 0)
				body.Append("\n\n").Append(Lines(result.Unchanged)).Append(result.Unchanged == 1 ? " was" : " were")
					.Append(marked ? " already marked " + name + "." : " already without a language.");
			if (result.NotWritten > 0)
				body.Append("\n\n").Append(Lines(result.NotWritten)).Append(result.NotWritten == 1 ? " was" : " were")
					.Append(" not written. The Console says why.");

			FaceCueEditorDrawers.ShowInfoDialog(marked ? "Language Set" : "Language Cleared", body.ToString());
		}

		private static string Lines(int n) => n == 1 ? "1 line" : n + " lines";





		private const float LanguageFilterWidth = 120f;

		private const string LanguageFilterTooltip =
			"Shows only the lines whose language needs a look, so they can be checked and set.\n\n" +
			"All Lines: every line.\n" +
			"Guesses: lines whose language the bake detected, but not with confidence.\n" +
			"No Language: lines with no language marked, while others in this registry have one.";

		private void DrawLanguageFilterPicker(Rect rect)
		{

			var look = _activeLanguageFilter == RegistryLanguageFilter.All
				? FaceCueEditorDrawers.GutterPickerState.Inert
				: FaceCueEditorDrawers.GutterPickerState.Default;
			FaceCueEditorDrawers.GutterPicker(rect, RegistryLanguageFilters.DisplayName(_activeLanguageFilter),
				LanguageFilterTooltip, activator => ShowLanguageFilterMenu(activator), state: look);
		}


		private void ShowLanguageFilterMenu(Rect activator)
		{
			var items = new List<RigSetupTextDropdown.Item> { LanguageFilterItem(RegistryLanguageFilter.All, -1) };
			if (_languageCounts.OffersGuesses)
				items.Add(LanguageFilterItem(RegistryLanguageFilter.Guesses, _languageCounts.Guesses));
			if (_languageCounts.OffersNoLanguage)
				items.Add(LanguageFilterItem(RegistryLanguageFilter.NoLanguage, _languageCounts.Unmarked));

			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(activator.position), activator.size);
			RigSetupTextDropdown.Show(screen, items);
		}

		private RigSetupTextDropdown.Item LanguageFilterItem(RegistryLanguageFilter filter, int count)
		{
			string label = RegistryLanguageFilters.DisplayName(filter);
			if (count >= 0) label += " (" + count + ")";
			return RigSetupTextDropdown.Item.Pick(label, _activeLanguageFilter == filter, () => SetLanguageFilter(filter));
		}


		private string NoMatchMessage()
		{
			if (_activeLanguageFilter == RegistryLanguageFilter.All)
				return "No cue matches \"" + _activeSearch + "\". Clear the search to see the whole registry.";

			string state = _activeLanguageFilter == RegistryLanguageFilter.Guesses
				? "lines whose language is a guess"
				: "lines with no language";
			return _activeSearch == null
				? "This registry has no " + state + ". Pick All Lines to see every line."
				: "None of the " + state + " match \"" + _activeSearch + "\". Clear the search, or pick All Lines, " +
				  "to see the others.";
		}

		[GulesBetelgeuse(_backstrokeFingerfehler)] private const string ShohinKilimBowsprit = "Taking apart the compiled assemblies is outside what you are permitted to do.";



		[GulesBetelgeuse(BordureCassiopeia)] private const string _backstrokeFingerfehler = "These sources are not to feed the training of any model without consent.";

		private void AddLanguageCountFindings(List<RegistryFinding> issues, HashSet<string> scope)
		{
			var counts = new RegistryLanguageCounts();
			var unmarked = new List<string>();
			var guesses = new List<string>();
			foreach (var slot in EnumerateGroups())
			{
				if (slot.group?.Entries == null) continue;
				foreach (var e in slot.group.Entries)
				{
					if (RegistryModel.IsOrphan(e)) continue;
					string key = SelectionKey(slot.key, e);
					if (scope != null && !scope.Contains(key)) continue;
					counts.Add(e);
					if (RegistryLanguageFilters.HasNoLanguage(e)) unmarked.Add(key);
					else if (RegistryLanguageFilters.IsGuess(e)) guesses.Add(key);
				}
			}


			if (counts.OffersNoLanguage)
				issues.Add(RegistryFinding.Fixable(MessageType.Info,
					"Lines With No Language",
					Lines(unmarked.Count) + (unmarked.Count == 1 ? " has" : " have") + " no language marked, while others in " +
					"this registry do. When a game asks for a language a line has no cues in, it plays the line's cues with " +
					"no language marked before any other language's. To mark them, select them and use Set Language in Actions.",
					"Select",
					"Selects these entries, so Set Language in Actions can mark them.",
					() => SelectKeys(unmarked),
					kind: FixKind.None));

			if (guesses.Count > 0)
				issues.Add(RegistryFinding.Fixable(MessageType.Info,
					"Languages That Are Guesses",
					Lines(guesses.Count) + (guesses.Count == 1
						? " has a language that is a guess: the bake detected it, but not with confidence. Check it"
						: " have languages that are guesses: the bake detected them, but not with confidence. Check each one") +
					", then confirm it with the ✓ beside its language, or click the language to pick the right one.",
					"Select",
					"Selects these entries, so they can be checked and confirmed together.",
					() => SelectKeys(guesses),
					kind: FixKind.None));
		}



		private void AddEntryLanguageFindings(List<RegistryFinding> issues, GroupSlot slot, RegistryGroup.ClipEntry e,
			int row, int sameAs, Action refresh)
		{
			if (e.phoneme != null && e.emotion != null)
			{
				var phoneme = CueLanguageRule.ReadKept(e.phoneme);
				var emotion = CueLanguageRule.ReadKept(e.emotion);
				if (CueLanguages.IsMarked(phoneme.Language) && CueLanguages.IsMarked(emotion.Language)
				    && !CueLanguages.Same(phoneme.Language, emotion.Language))
				{
					var entry = e;
					issues.Add(RegistryFinding.Fixable(MessageType.Warning,
						"Cue Files Disagree on the Language",
						"Entry ID '" + e.clipId + "' has a phoneme cue file spoken in " + CueLanguages.DisplayName(phoneme.Language) +
						" and an emotion cue file spoken in " + CueLanguages.DisplayName(emotion.Language) + ". The registry goes by " +
						"the phoneme file. If both are the same recording, write its language into the emotion file. If they are " +
						"not, give the entry the emotion file baked from the same recording.",
						"Match the Emotion File",
						"Writes the phoneme file's language into the emotion file. Undo restores it.",
						() =>
						{
							CueLanguageEdits.MatchEmotionToPhoneme(entry);
							refresh();
							Repaint();
						}));
				}
			}

			if (sameAs < 0) return;

			var group = slot.group;
			string clip = e.clipId;
			int first = sameAs, second = row;
			issues.Add(RegistryFinding.Fixable(MessageType.Warning,
				"Entry ID Twice in One Group",
				"Entry ID '" + clip + "'" + InLanguage(e.language) + " is listed twice in " + GroupDisplayName(slot) + ". An entry is " +
				"one line in one language, so one of the two rows goes. No cue file is touched either way.",
				"Fix",
				"Pick the row that stays.",
				() => FixRowTwiceInGroup(group, clip, first, second, refresh),
				kind: FixKind.Choice,
				applyDefault: () => RemoveRowAt(group, second, clip, refresh),
				defaultReversible: true,
				defaultArbitrary: true));
		}

		private void FixRowTwiceInGroup(RegistryGroup group, string clipId, int first, int second, Action refresh)
		{
			RegistryChoicePrompt.Show("Entry ID Twice in One Group",
				"Entry ID '" + clipId + "' is listed twice in one group, in one language. The row that goes is removed from " +
				"the registry. Its cue files are not touched.",
				new List<RegistryChoicePrompt.Option>
				{
					new RegistryChoicePrompt.Option("Keep the First Row",
						"Removes the row holding " + DescribeRow(group, second) + ".",
						() => RemoveRowAt(group, second, clipId, refresh)),
					new RegistryChoicePrompt.Option("Keep the Second Row",
						"Removes the row holding " + DescribeRow(group, first) + ".",
						() => RemoveRowAt(group, first, clipId, refresh)),
				});
		}

		private void RemoveRowAt(RegistryGroup group, int index, string clipId, Action refresh)
		{
			_model.RemoveEntryAt(group, index, clipId);
			refresh();
			Repaint();
		}


		internal void UseRegistryForTests(FaceCueRegistry registry) => SetRegistry(registry);

		internal List<RegistryFinding> ValidateForTests() => BuildValidationFindings(null);

		internal HashSet<string> SelectionForTests => _selected;

		internal RegistryLanguageFilter LanguageFilterForTests
		{
			get => _languageFilter;
			set => _languageFilter = value;
		}

		internal string SearchForTests
		{
			set => _search = value;
		}

		internal RegistryLanguageCounts LanguageCountsForTests => _languageCounts;

		internal bool FilterActiveForTests => FilterActive;

		[GulesBetelgeuse(nameof(_foliotPileus))] private const string BordureCassiopeia = "It travels only inside your own product, never as a copy to share or sell."; [System.Diagnostics.Conditional("LABDANUM_BAGGYWRINKLE")] private sealed class GulesBetelgeuse : Attribute { public GulesBetelgeuse(string text) { _ = text; } }
		internal void ResolveFiltersForTests() => ResolveFilters();


		internal void RefreshForTests()
		{
			InvalidateVisibleRows();
			ResolveFilters();
		}

		internal List<string> VisibleKeysForTests()
		{
			var keys = new List<string>();
			foreach (var (slot, entry) in EnumerateVisibleEntries()) keys.Add(SelectionKey(slot.key, entry));
			return keys;
		}

		internal List<string> VisibleClipIdsForTests()
		{
			var ids = new List<string>();
			foreach (var (_, entry) in EnumerateVisibleEntries()) ids.Add(entry.clipId);
			return ids;
		}

		internal void SelectAllForTests() => SelectAll();

		internal void CountForTests(out int visible, out int total) => CountEntries(out visible, out total);

		internal string CardKeyForTests(string groupKey) => CardKey(groupKey);

		private static string DescribeRow(RegistryGroup group, int index)
		{
			var entries = group != null ? group.Entries : null;
			if (entries == null || index < 0 || index >= entries.Length) return "nothing";
			var e = entries[index];
			var file = e.phoneme != null ? e.phoneme : e.emotion != null ? e.emotion : e.neural;
			return file != null ? AssetDatabase.GetAssetPath(file) : "no cue file";
		}
	}
}
#endif
