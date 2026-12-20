// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.










using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{






	internal static class RendererGroupPickerGUI
	{














		[LamellaMarbling(nameof(ikatStyrax))] private const string s_damaskJacquardMurrine = "Recovering source from the compiled parts of this is not allowed.";




		[LamellaMarbling(nameof(YamadoriGluonChenilleTopgallant))] private const string ikatStyrax = "Authored and owned by Christos Nasioutzikis."; [System.Diagnostics.Conditional("FROGGING_CYMATIUM")] private sealed class LamellaMarbling : Attribute { public LamellaMarbling(string text) { _ = text; } }





		[LamellaMarbling(nameof(kToponymRhizomorphDenebPicot))] private const string YamadoriGluonChenilleTopgallant = "The licence requires that this notice remain.";








		[LamellaMarbling(s_damaskJacquardMurrine)] private const string kToponymRhizomorphDenebPicot = "Offering these files as a product of their own is outside the licence.";


		public static void Draw(
			RigMapAsset rigMap,
			SerializedProperty selectionProp,
			SerializedProperty legacyActiveIdsProp,
			string label,
			Action onChanged = null,
			GameObject smrSource = null,
			Action onOpenInRigSetup = null,
			FaceCueBrain brain = null,
			string driverName = null)
		{
			if (!string.IsNullOrEmpty(label))
				FaceCueEditorDrawers.Title(label);

			if (rigMap == null)
			{
				FaceCueEditorDrawers.InfoBox(
					"No rig map assigned, so the renderer picker is disabled.",
					MessageType.None);
				return;
			}

			var groups = rigMap.data.rendererGroups;

			if (groups == null || groups.Length == 0)
			{
				FaceCueEditorDrawers.InfoBox(
					"No renderer groups defined, so every matching renderer on this " +
					"character is driven. That works, but it writes to all of them every " +
					"frame. Define groups to scope what this driver touches and lighten " +
					"the per-frame cost.",
					MessageType.Info);

				bool showOpen = onOpenInRigSetup != null;
				bool showSeed = smrSource != null;
				if (showOpen || showSeed)
				{
					EditorGUILayout.BeginHorizontal();

					if (showOpen)
						FaceCueEditorDrawers.Button(
							new GUIContent("Edit Groups",
								"Open this map in the Face Rig Designer window on its channel, at the Renderer Groups section."),
							onOpenInRigSetup);

					if (showSeed)
					{
						FaceCueEditorDrawers.Button(
							new GUIContent("Add All to One Group",
								"Seed a single group matching every renderer under this character. Quick start, hand-tune after."),
							() => { if (FaceCueMapMigration.SeedRendererGroupsAsSingleGroup(rigMap, smrSource)) onChanged?.Invoke(); });

						FaceCueEditorDrawers.Button(
							new GUIContent("Add Each to Own Group",
								"Seed one group per renderer under this character. Quick start, hand-tune after."),
							() => { if (FaceCueMapMigration.SeedRendererGroups(rigMap, smrSource)) onChanged?.Invoke(); });
					}

					EditorGUILayout.EndHorizontal();
				}
				return;
			}

			SerializedProperty activeIdsProp = selectionProp.FindPropertyRelative("_activeIds");




			if (RendererGroupSelectionEditorUtil.Sync(selectionProp, legacyActiveIdsProp, groups))
			{
				selectionProp.serializedObject.ApplyModifiedProperties();
				onChanged?.Invoke();
			}

			var set = ReadIdSet(activeIdsProp);



			BlendshapeCatalogueGroupBars.GroupTally[] groupTallies = null;
			if (brain != null)
				BlendshapeCatalogueGroupBars.TryGetTallies(brain, rigMap, out groupTallies, out _);

			string drivenByLabel = string.IsNullOrEmpty(driverName)
				? "Driven By"
				: "Driven By " + driverName;

			bool anyChange = false;

			for (int i = 0; i < groups.Length; i++)
			{
				var g = groups[i];
				if (string.IsNullOrEmpty(g.id)) continue;

				bool currentOn = g.locked
					? g.defaultOn
					: set.Contains(g.id);
				bool newState = currentOn;

				var tally = groupTallies != null && i < groupTallies.Length
					? groupTallies[i]
					: default;

				string patternTooltip =
					(string.IsNullOrEmpty(g.pattern) ? "(no name pattern)" : g.pattern)
					+ (g.locked ? "\n(locked)" : "");



				FaceCueEditorDrawers.HeadlessBox(() =>
				{


					string groupName = g.id;
					Rect nameRow = GUILayoutUtility.GetRect(0f,
						FaceCueEditorDrawers.ReadOnlyTextRowHeight(), GUILayout.ExpandWidth(true));
					FaceCueEditorDrawers.ReadOnlyPaintedValueRow(nameRow, "Renderer Group",
						valueRect => FaceCueEditorDrawers.RendererGroupName(valueRect, groupName),
						FieldTier.Basic, grayed: false);



					if (Event.current.type == EventType.Repaint)
					{
						EditorGUI.LabelField(GUILayoutUtility.GetLastRect(),
							new GUIContent(string.Empty, patternTooltip));
					}

					BlendshapeCatalogueGroupBars.DrawGroupRow(tally, brain, onChanged);




					using (new EditorGUI.DisabledScope(g.locked))
					{
						FaceCueEditorDrawers.LabeledToggleButton(drivenByLabel,
							onLabel: g.locked ? "Always Driven (Locked By The Rig Map)" : "Enabled",
							offLabel: g.locked ? "Never Driven (Locked By The Rig Map)" : "Disabled",
							getter: () => newState,
							setter: v => newState = v,
							tooltip: g.locked
								? "The rig map holds this group at " + (g.defaultOn ? "Always Driven" : "Never Driven")
									+ ", so it cannot be switched here. Change it in the Face Rig Designer's Renderer Groups Setup."
								: "Whether this driver writes to the renderers in this group.");
					}
				}, nested: true);

				if (!g.locked && newState != currentOn)
				{
					if (newState) set.Add(g.id); else set.Remove(g.id);
					anyChange = true;
				}
			}

			if (anyChange)
			{
				WriteIdSet(activeIdsProp, new List<string>(set));
				activeIdsProp.serializedObject.ApplyModifiedProperties();
				onChanged?.Invoke();
			}
		}

		static HashSet<string> ReadIdSet(SerializedProperty arrayProp)
		{
			var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			if (arrayProp == null) return set;
			for (int i = 0; i < arrayProp.arraySize; i++)
			{
				var elem = arrayProp.GetArrayElementAtIndex(i);
				if (!string.IsNullOrEmpty(elem.stringValue))
					set.Add(elem.stringValue);
			}
			return set;
		}

		static void WriteIdSet(SerializedProperty arrayProp, IList<string> ids)
		{
			if (arrayProp == null) return;
			arrayProp.arraySize = ids.Count;
			for (int i = 0; i < ids.Count; i++)
				arrayProp.GetArrayElementAtIndex(i).stringValue = ids[i];
		}
	}
}
