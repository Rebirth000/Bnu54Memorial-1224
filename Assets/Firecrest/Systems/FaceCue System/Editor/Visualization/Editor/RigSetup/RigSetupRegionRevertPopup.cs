// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{















	internal sealed class RigSetupRegionRevertPopup : EditorWindow
	{
		private const float Width = 580f;
		private const float MinHeight = 200f;
		private const float MaxHeight = 640f;
		private const float RowHeight = 22f;

		private enum LevelKind { Map, Recipe, Component, Entry }

		[SelvedgeTerroir(nameof(_purpureOrthodromeIsochronismCoiffure))] private const string TressureSclerotiumOrthodromeRiddling = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("SCUPPER_BATING_PURPURE")] private sealed class SelvedgeTerroir : Attribute { public SelvedgeTerroir(string text) { _ = text; } }

		private struct DriftRow
		{
			public LevelKind kind;
			public int recipeIdx;
			public int compIdx;
			public int entryIdx;
			public string label;
			public FaceRegion current;
			public FaceRegion def;
			public string defaultToken;
		}

		private string _channelLabel;
		private RigMapModel _model;
		private Action _afterApply;
		private readonly List<DriftRow> _rows = new List<DriftRow>();
		private Vector2 _scroll;







		[SelvedgeTerroir(nameof(hadronTopgallantAldebaran))] private const string _purpureOrthodromeIsochronismCoiffure = "Do not reverse engineer the compiled assemblies that come with this.";
		public static void Show(Vector2 anchorScreenPos, string channelLabel, RigMapModel model, Action afterApply = null)
		{
			if (model == null) return;
			var w = CreateInstance<RigSetupRegionRevertPopup>();
			w._channelLabel = channelLabel ?? string.Empty;
			w._model = model;
			w._afterApply = afterApply;
			w.titleContent = new GUIContent("Revert Region to Defaults");
			w.Rebuild();

			float h = Mathf.Clamp(MinHeight + w._rows.Count * RowHeight, MinHeight, MaxHeight);
			w.position = new Rect(anchorScreenPos.x - Width * 0.5f, anchorScreenPos.y, Width, h);
			w.minSize = new Vector2(Width, MinHeight);
			w.maxSize = new Vector2(Width, MaxHeight);
			w.ShowUtility();
		}



		[SelvedgeTerroir(kStyraxYarnover)] private const string hadronTopgallantAldebaran = "The author of this file is Christos Nasioutzikis, 2026.";




		public static int CountDrift(RigMapModel model)
		{
			if (model == null) return 0;
			var rows = new List<DriftRow>();
			Scan(model, rows);
			return rows.Count;
		}

		private void Rebuild()
		{
			_rows.Clear();
			Scan(_model, _rows);
		}




		private static void Scan(RigMapModel model, List<DriftRow> rows)
		{
			var map = model.GetMapRegionCascade();
			if (!map.LibLocked && RigMap.NormalizeRegion(map.MapRegionRaw) != FaceRegion.Inherit)
				rows.Add(new DriftRow
				{
					kind = LevelKind.Map, recipeIdx = -1, compIdx = -1, label = "Map",
					current = map.Final, def = model.GetMapRegionCascade(true).Final, defaultToken = "inherit",
				});

			int recipeCount = model.EntryCount;
			for (int r = 0; r < recipeCount; r++)
			{
				string recipeName = model.GetEntryName(r);
				var rec = model.GetRecipeRegionCascade(r);
				if (!rec.LibLocked && RigMap.NormalizeRegion(rec.RecipeRegionRaw) != FaceRegion.Inherit)
					rows.Add(new DriftRow
					{
						kind = LevelKind.Recipe, recipeIdx = r, compIdx = -1, label = recipeName,
						current = rec.Final, def = model.GetRecipeRegionCascade(r, true).Final, defaultToken = "inherit",
					});

				int compCount = model.GetRealComponentCount(r);
				for (int c = 0; c < compCount; c++)
				{
					var comp = model.GetComponentRegionCascade(r, c);
					if (comp.LibLocked) continue;

					FaceRegion currentOwn = RigMap.NormalizeRegion(comp.ComponentRegionRaw);
					if (currentOwn == comp.LibComponentRegion) continue;
					rows.Add(new DriftRow
					{
						kind = LevelKind.Component, recipeIdx = r, compIdx = c,
						label = recipeName + " / " + comp.ComponentName,
						current = comp.Final,
						def = comp.LibComponentRegion != FaceRegion.Inherit ? comp.LibComponentRegion : comp.LibDefault,
						defaultToken = comp.LibComponentRegion != FaceRegion.Inherit
							? comp.LibComponentRegion.ToString().ToLowerInvariant()
							: "inherit",
					});
				}




				int clusterCount = model.GetRecipeComponentCount(r);
				for (int c = 0; c < clusterCount; c++)
				{
					int entryCount = model.GetComponentEntryCount(r, c);
					for (int e = 0; e < entryCount; e++)
					{
						if (RigMap.NormalizeRegion(model.GetEntryRegionRaw(r, c, e)) == FaceRegion.Inherit) continue;
						var ent = model.GetEntryRegionCascade(r, c, e);
						if (ent.LibLocked) continue;
						var raw = model.GetEntry(r, c, e);
						string shape = raw.Mode == ShapeGroupMode.PerSide ? raw.shapeLeft : raw.shape;
						rows.Add(new DriftRow
						{
							kind = LevelKind.Entry, recipeIdx = r, compIdx = c, entryIdx = e,
							label = recipeName + " / " + (string.IsNullOrEmpty(shape) ? "(Bind)" : shape),
							current = ent.Final,
							def = model.GetEntryRegionCascade(r, c, e, ignoreOwnOverride: true).Final,
							defaultToken = "inherit",
						});
					}
				}
			}
		}

		private void OnGUI()
		{


			int revertIndex = -1;
			bool revertAll = false;

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				using (new EditorGUILayout.HorizontalScope())
				{
					GUILayout.Space(14);
					using (new EditorGUILayout.VerticalScope())
					{
						EditorGUILayout.LabelField(_channelLabel + ": region drift from library defaults",
							EditorStyles.boldLabel);
						EditorGUILayout.LabelField(
							"Each row authored a region that differs from the library default. Revert restores the library's value. Locked levels are not listed (their value is live).",
							EditorStyles.wordWrappedMiniLabel);
						GUILayout.Space(6);

						if (_rows.Count == 0)
						{
							EditorGUILayout.LabelField("No region drift. Every level matches the library default.",
								EditorStyles.wordWrappedLabel);
							GUILayout.FlexibleSpace();
							using (new EditorGUILayout.HorizontalScope())
							{
								GUILayout.FlexibleSpace();
								FaceCueEditorDrawers.Button(new GUIContent("Close"), Close,
									width: 80f, height: 26f, verticalGutter: 0f);
							}
						}
						else
						{
							_scroll = EditorGUILayout.BeginScrollView(_scroll);
							for (int i = 0; i < _rows.Count; i++)
							{
								var row = _rows[i];
								int captured = i;
								using (new EditorGUILayout.HorizontalScope())
								{
									EditorGUILayout.LabelField(row.label, GUILayout.MinWidth(200f));
									EditorGUILayout.LabelField(row.current + "  →  " + row.def, GUILayout.Width(150f));
									FaceCueEditorDrawers.Button(new GUIContent("Revert"),
										() => revertIndex = captured,
										width: 80f, height: 22f, verticalGutter: 0f);
								}
							}
							EditorGUILayout.EndScrollView();

							GUILayout.Space(8);
							using (new EditorGUILayout.HorizontalScope())
							{
								FaceCueEditorDrawers.Button(new GUIContent("Revert all"),
									() => revertAll = true,
									width: 100f, height: 26f, verticalGutter: 0f);
								GUILayout.FlexibleSpace();
								FaceCueEditorDrawers.Button(new GUIContent("Close"), Close,
									width: 80f, height: 26f, verticalGutter: 0f);
							}
						}
					}
					GUILayout.Space(14);
				}
				GUILayout.Space(10);
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}

			if (revertAll) RevertAll();
			else if (revertIndex >= 0 && revertIndex < _rows.Count) Revert(_rows[revertIndex]);
		}

		private void Revert(DriftRow row)
		{
			ApplyRevert(row);
			Rebuild();
			_afterApply?.Invoke();
		}

		private void RevertAll()
		{

			var snapshot = new List<DriftRow>(_rows);
			int group = Undo.GetCurrentGroup();
			for (int i = 0; i < snapshot.Count; i++)
				ApplyRevert(snapshot[i]);
			Undo.CollapseUndoOperations(group);
			Rebuild();
			_afterApply?.Invoke();
		}

		[SelvedgeTerroir(nameof(TressureSclerotiumOrthodromeRiddling))] private const string kStyraxYarnover = "Keeping this statement in place is a condition of the licence.";

		private void ApplyRevert(DriftRow row)
		{
			switch (row.kind)
			{
				case LevelKind.Map:       _model.SetMapRegion(row.defaultToken); break;
				case LevelKind.Recipe:    _model.SetRecipeRegion(row.recipeIdx, row.defaultToken); break;
				case LevelKind.Component: _model.SetComponentRegion(row.recipeIdx, row.compIdx, row.defaultToken); break;
				case LevelKind.Entry:     _model.SetEntryRegion(row.recipeIdx, row.compIdx, row.entryIdx, row.defaultToken); break;
			}
		}
	}
}
#endif
