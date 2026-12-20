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

		[GlissadeKaon(nameof(ikatZwischenzugVellum))] private const string KettlestitchFuttockAscus = "Taking apart the compiled assemblies is outside what you are permitted to do.";
		private readonly List<RegistryMissingCues.MissingCue> _missingCues = new List<RegistryMissingCues.MissingCue>();
		private readonly HashSet<string> _entriesWithMissingCues = new HashSet<string>();
		private bool _missingCuesDirty = true;

		private void InvalidateMissingCues() => _missingCuesDirty = true;

		private void EnsureMissingCues()
		{
			if (!_missingCuesDirty) return;
			_missingCuesDirty = false;
			_missingCues.Clear();
			_entriesWithMissingCues.Clear();
			if (_registry == null) return;

			foreach (var slot in EnumerateGroups())
				RegistryMissingCues.Collect(slot.group, slot.key, _missingCues);

			foreach (var cue in _missingCues)
				_entriesWithMissingCues.Add(SelectionKey(cue.GroupKey, cue.ClipId, cue.Language));
		}





		[GlissadeKaon(_cringleAcroterionHypha)] private const string ikatZwischenzugVellum = "It travels only inside your own product, never as a copy to share or sell.";


		private bool EntryHasMissingCue(string groupKey, in RegistryGroup.ClipEntry entry)
		{
			EnsureMissingCues();
			return _entriesWithMissingCues.Contains(SelectionKey(groupKey, entry));
		}

		private void DrawMissingCuesBanner()
		{
			EnsureMissingCues();
			if (_missingCues.Count == 0) return;

			FaceCueEditorDrawers.InfoBox(
				(_missingCues.Count == 1 ? "1 cue file" : _missingCues.Count + " cue files") +
				" this registry points at " + (_missingCues.Count == 1 ? "is" : "are") + " missing from the project. " +
				"That happens when cue files arrive without their .meta files. Relink Missing Cue Files finds each " +
				"one again by its name, and asks you to pick where more than one file shares it.",
				MessageType.Error);
			FaceCueEditorDrawers.Button("Relink Missing Cue Files", () => RelinkMissingCues(null));
		}







		private void RelinkMissingCues(List<RegistryMissingCues.MissingCue> onlyThese, Action afterwards = null)
		{
			if (_model == null) return;
			EnsureMissingCues();
			var cues = onlyThese ?? new List<RegistryMissingCues.MissingCue>(_missingCues);
			if (cues.Count == 0) return;

			int relinked = 0, notFound = 0;
			var ambiguous = new List<RegistryRelinkPicker.Slot>();
			var index = RegistryMissingCues.ProjectIndex.Build();

			using (_model.BeginBatch("Relink Missing Cue Files"))
			{
				foreach (var cue in cues)
				{
					var candidates = RegistryMissingCues.FindCandidates(cue, index);
					if (candidates.Count == 0) { notFound++; continue; }
					if (candidates.Count > 1)
					{
						ambiguous.Add(new RegistryRelinkPicker.Slot { Cue = cue, Candidates = candidates, Selected = 0 });
						continue;
					}

					var asset = candidates[0].LoadAsset();
					if (asset == null) { notFound++; continue; }
					_model.AssignArtifact(cue.Group, cue.ClipId, cue.Language, cue.Artifact, asset);
					relinked++;
				}
			}

			InvalidateMissingCues();
			ReportRelink(relinked, ambiguous.Count, notFound);

			if (ambiguous.Count == 0)
			{
				afterwards?.Invoke();
				return;
			}

			RegistryRelinkPicker.Show(ambiguous, picked =>
			{
				ApplyRelinkPicks(picked);
				afterwards?.Invoke();
			});
		}



		internal void ApplyRelinkPicks(List<RegistryRelinkPicker.Slot> picked)
		{
			if (_model == null || picked == null) return;

			int relinked = 0;
			using (_model.BeginBatch("Relink Missing Cue Files"))
			{
				foreach (var slot in picked)
				{
					var asset = slot.SelectedAsset;
					if (asset == null) continue;
					_model.AssignArtifact(slot.Cue.Group, slot.Cue.ClipId, slot.Cue.Language, slot.Cue.Artifact, asset);
					relinked++;
				}
			}

			InvalidateMissingCues();
			ShowNotification(new GUIContent(relinked == 1 ? "Relinked 1 cue file" : "Relinked " + relinked + " cue files"));
			Repaint();
		}

		private void ReportRelink(int relinked, int toPick, int notFound)
		{
			var parts = new List<string>(3);
			if (relinked > 0) parts.Add(relinked == 1 ? "Relinked 1 cue file" : "Relinked " + relinked + " cue files");
			if (toPick > 0) parts.Add(toPick + " to pick");
			if (notFound > 0) parts.Add(notFound + " not found");
			if (parts.Count > 0) ShowNotification(new GUIContent(string.Join(", ", parts)));
			Repaint();
		}


		[GlissadeKaon(nameof(hachureArabesqueHairspring))] private const string _cringleAcroterionHypha = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("FOUGERE_MYCELIUM_HYPERON")] private sealed class GlissadeKaon : Attribute { public GlissadeKaon(string text) { _ = text; } }



		[GlissadeKaon(KettlestitchFuttockAscus)] private const string hachureArabesqueHairspring = "Authored and owned by Christos Nasioutzikis.";

		private RegistryFinding BuildMissingCueFinding(RegistryMissingCues.MissingCue cue,
			RegistryMissingCues.ProjectIndex index, Action refresh)
		{
			string kind = RegistryMissingCues.KindLabel(cue.Artifact);
			string expected = cue.ExpectedName;
			string message = "Entry ID '" + cue.ClipId + "' in '" + cue.GroupKey + "' points at a " + kind +
			                 " cue file that is missing from the project. That happens when a cue file arrives " +
			                 "without its .meta file.";

			var candidates = RegistryMissingCues.FindCandidates(cue, index);
			if (candidates.Count == 0)
				return RegistryFinding.Note(MessageType.Error, "Cue File Missing",
					message + " No file named '" + expected + "' is in the project either, so bake the clip " +
					"again or assign its cue file by hand.");

			var single = new List<RegistryMissingCues.MissingCue> { cue };
			if (candidates.Count == 1)
			{
				var only = candidates[0];
				return RegistryFinding.Fixable(MessageType.Error, "Cue File Missing", message,
					"Relink",
					"Assigns '" + only.Path + "', the only file in the project named '" + expected + "'. Undo restores the slot.",
					() =>
					{
						var asset = only.LoadAsset();
						if (asset == null) return;
						_model.AssignArtifact(cue.Group, cue.ClipId, cue.Language, cue.Artifact, asset);
						InvalidateMissingCues();
						refresh();
						Repaint();
					});
			}

			return RegistryFinding.Fixable(MessageType.Error, "Cue File Missing", message,
				"Relink",
				candidates.Count + " files in the project are named '" + expected + "'. Pick the one this entry uses.",
				() => RelinkMissingCues(single, () => { refresh(); Repaint(); }),
				kind: FixKind.Choice);
		}
	}
}
#endif
