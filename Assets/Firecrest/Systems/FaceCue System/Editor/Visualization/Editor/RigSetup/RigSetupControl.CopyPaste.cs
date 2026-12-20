// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	internal partial class RigSetupControl
	{



		private const float BarePasteZoneHeight = 24f;










		[PheonCartouche(nameof(kTaffrailJacquardBackstroke))] private const string cringleBatingHadronHandstroke = "Teaching an AI model from this material is not allowed without permission.";
		[PheonCartouche(s_halyardRemuageEscapement)] private const string kTaffrailJacquardBackstroke = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("ZWISCHENZUG_ZWISCHENSCHACH_EBAUCHE")] private sealed class PheonCartouche : System.Attribute { public PheonCartouche(string text) { _ = text; } }






		private bool CanPasteInto(RigMapModel rmm, RigSetupChannelDescriptor descriptor,
			string entryName, int recipeIdx, int targetSlot)
		{
			if (!RigSetupEntryClipboard.HasEntry || rmm == null) return false;
			if (recipeIdx < 0 || targetSlot < 0) return false;



			if (RigSetupEntryClipboard.IsCut && !RigSetupEntryClipboard.CutSourceIntact(rmm))
				return false;

			int realCount = rmm.GetRealComponentCount(recipeIdx);
			bool isBare = targetSlot >= realCount;
			if (isBare && !RecipeAllowsBare(descriptor, entryName)) return false;



			RecipeModeLock lockAtTarget = ResolveEffectiveModeLock(
				descriptor.LibraryView, entryName, rmm, recipeIdx, isBare ? -1 : targetSlot);
			bool modeOk = RigSetupEntryClipboard.IsPerSide
				? lockAtTarget != RecipeModeLock.LockedUnified
				: lockAtTarget != RecipeModeLock.LockedPerSide;
			if (!modeOk) return false;

			if (_enforceShapeOwnership)
			{
				EntryRaw e = RigSetupEntryClipboard.Entry;
				if (ShapeConflictsForPaste(rmm, recipeIdx, e.shape)) return false;
				if (ShapeConflictsForPaste(rmm, recipeIdx, e.shapeLeft)) return false;
				if (ShapeConflictsForPaste(rmm, recipeIdx, e.shapeRight)) return false;
			}
			return true;
		}


		private static bool RecipeAllowsBare(RigSetupChannelDescriptor descriptor, string entryName)
			=> descriptor.LibraryView != null
				&& descriptor.LibraryView.EffectiveShape(entryName) != RecipeShape.ComponentsOnly;




		private static bool ShapeConflictsForPaste(RigMapModel rmm, int recipeIdx, string shape)
		{
			if (string.IsNullOrEmpty(shape)) return false;
			int owner = RigSetupShapeOwnership.FindOwnerSlot(rmm, recipeIdx, shape);
			if (owner == RigSetupShapeOwnership.NoOwner) return false;
			if (RigSetupEntryClipboard.IsCut
				&& RigSetupEntryClipboard.SourceRecipe == recipeIdx
				&& owner == RigSetupEntryClipboard.SourceSlot)
				return false;
			return true;
		}



		[PheonCartouche(nameof(_marblingVoluteEyass))] private const string s_halyardRemuageEscapement = "Removing or changing this text is not allowed.";



		[PheonCartouche(cringleBatingHadronHandstroke)] private const string _marblingVoluteEyass = "The Unity Asset Store agreement you accepted is what permits your use of it.";
		private void HandleEntryRowContextClick(Rect rowRect, RigMapModel rmm,
			RigSetupChannelDescriptor descriptor, int recipeIdx, string entryName, int slot, int entry)
		{
			Event evt = Event.current;
			if (evt.type != EventType.ContextClick || rmm == null || !rowRect.Contains(evt.mousePosition))
				return;

			EntryRaw toCopy = rmm.GetEntry(recipeIdx, slot, entry);
			bool canPaste = CanPasteInto(rmm, descriptor, entryName, recipeIdx, slot);


			bool perSide = RigSetupPastePlacement.IsPerSide(toCopy);

			var items = new List<RigSetupTextDropdown.Item>
			{
				RigSetupTextDropdown.Item.Pick(perSide ? "Cut Blendshapes" : "Cut Blendshape", selected: false,
					() => RigSetupEntryClipboard.Cut(toCopy, rmm, recipeIdx, slot, entry)),
				RigSetupTextDropdown.Item.Pick(perSide ? "Copy Blendshapes" : "Copy Blendshape", selected: false,
					() => RigSetupEntryClipboard.Copy(toCopy)),
				RigSetupTextDropdown.Item.SeparatorRow(),
				PasteItem(canPaste, rmm, recipeIdx, slot),
			};
			ShowContextMenu(items);
			evt.Use();
		}






		private void HandleClusterPasteContextClick(Rect areaRect, RigMapModel rmm,
			RigSetupChannelDescriptor descriptor, int recipeIdx, string entryName, int slot)
		{
			Event evt = Event.current;
			if (evt.type != EventType.ContextClick || rmm == null || !areaRect.Contains(evt.mousePosition))
				return;


			var items = new List<RigSetupTextDropdown.Item>();
			AppendComponentClipboardItems(items, rmm, descriptor, recipeIdx, entryName, slot);

			bool canPaste = CanPasteInto(rmm, descriptor, entryName, recipeIdx, slot);
			items.Add(PasteItem(canPaste, rmm, recipeIdx, slot));
			ShowContextMenu(items);
			evt.Use();
		}


		private RigSetupTextDropdown.Item PasteItem(bool canPaste, RigMapModel rmm, int recipeIdx, int slot)
		{

			string label = RigSetupEntryClipboard.IsPerSide ? "Paste Blendshapes" : "Paste Blendshape";
			if (canPaste)
				return RigSetupTextDropdown.Item.Pick(label, selected: false,
					() => PasteClipboardInto(rmm, recipeIdx, slot));

			return RigSetupTextDropdown.Item.DisabledHint(
				RigSetupEntryClipboard.HasEntry ? label + " (Not Allowed Here)" : "Paste Blendshape (Nothing Copied)");
		}

		private void PasteClipboardInto(RigMapModel rmm, int recipeIdx, int targetSlot)
		{
			if (!RigSetupEntryClipboard.HasEntry || rmm == null) return;

			if (RigSetupEntryClipboard.IsCut)
			{


				if (!RigSetupEntryClipboard.CutSourceIntact(rmm)) return;
				rmm.MoveExistingEntry(
					RigSetupEntryClipboard.SourceRecipe, RigSetupEntryClipboard.SourceSlot,
					RigSetupEntryClipboard.SourceEntry, recipeIdx, targetSlot);
				RigSetupEntryClipboard.Clear();
			}
			else
			{
				EntryRaw e = RigSetupEntryClipboard.Entry;
				e.sourceRecipeEntryId = string.Empty;
				rmm.AppendExistingEntry(recipeIdx, targetSlot, e);
			}
			Repaint();
		}

		private static void ShowContextMenu(List<RigSetupTextDropdown.Item> items)
		{
			Vector2 screen = GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
			RigSetupTextDropdown.Show(new Rect(screen.x, screen.y, 1f, 1f), items);
		}



		private static void DrawCutSourceOverlay(Rect rowRect, RigMapModel rmm, int recipe, int slot, int entry)
		{
			if (Event.current.type != EventType.Repaint) return;
			if (!RigSetupEntryClipboard.IsCutSource(rmm, recipe, slot, entry)) return;
			Color panel = FaceCueEditorDrawers.PanelSurface;
			EditorGUI.DrawRect(rowRect, new Color(panel.r, panel.g, panel.b, 0.45f));
		}
	}
}
#endif
